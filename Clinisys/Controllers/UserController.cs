using Clinisys.Auth;
using Clinisys.Data;
using Clinisys.Models;
using Clinisys.RequestDTo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Clinisys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ClinisysDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public UserController(
            ClinisysDbContext context,
            UserManager<IdentityUser> userManager,
            ITokenService tokenService,
            IConfiguration configuration
            )
        {
            _context          = context;
            _userManager = userManager;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IResult> Login(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return Results.Unauthorized();
            }

            var roles = await _userManager.GetRolesAsync(user);
            var (accessToken, accessExpiresAt) = _tokenService.CreateToken(user, roles);

            var employee= await _context.Employee.FindAsync(user.Id);

            if (_tokenService.HasSuscription(employee.ClinicId))
                return Results.Unauthorized();

            var refreshToken = _tokenService.CreateRefreshToken();
            var refreshExpiresAt = DateTime.UtcNow.AddDays(_configuration.GetValue<int>("Jwt:RefreshTokenDays"));

            _context.RefreshTokens.Add(new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                Created = DateTime.UtcNow,
                Expires = refreshExpiresAt
            });
            await _context.SaveChangesAsync();

            return Results.Ok(new {
                user.Id, user.Email, roles,
                accessToken, accessExpiresAt,
                refreshToken, refreshExpiresAt
            });
        }

        [HttpPost]
        [Route("register")]
        public async Task<IResult> Register(Signup request)
        {
            var user = new IdentityUser { Email = request.Email, UserName = request.Email };
            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return Results.BadRequest(result.Errors);

            Clinic clinic = new Clinic
            {
                Id = new Guid().ToString(),
                Name = request.ClinicName,
                DateCreated = DateOnly.FromDateTime(DateTime.Now),
                SubscriptionId = "tryal"
            };
            var newClinic = await _context.Clinic.AddAsync(clinic);

            Employee employee = new Employee
            {
                Id = new Guid().ToString(),
                Name = request.Name,
                Surname = request.Surname,
                UserId = user.Id,
                ClinicId = clinic.Id
            };
            var newEmployee = await _context.AddAsync(employee);

            ClinicSuscription clinicSuscription = new ClinicSuscription
            {
                Id = new Guid().ToString(),
                ClinicId = clinic.Id,
                SuscriptionId = "tryal",
                SuscriptionDate = DateTime.Now,
                ExpireDate = DateTime.Now.AddDays(31)
            };
            var newSuscription = _context.AddAsync(clinicSuscription);

            await _context.SaveChangesAsync();

            return Results.Ok(new { mesage = "Acount Created"});
        }

        [HttpPost]
        [Route("refreshToken")]
        public   async Task<IResult> RefreshAsync(RefreshRequest request)
        {
            var existing = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token == request.RefreshToken);

            // Token we have never seen - reject.
            if (existing is null)
            {
                return Results.Unauthorized();
            }

            // Token exists but is not usable. If it was already revoked, someone is
            // replaying an old token - assume it was stolen and revoke the whole family.
            if (!existing.IsActive)
            {
                if (existing.Revoked is not null)
                {
                    await _tokenService.RevokeAllActiveTokensAsync(existing.UserId);
                }
                return Results.Unauthorized();
            }

            var user = await _userManager.FindByIdAsync(existing.UserId);
            if (user is null)
            {
                return Results.Unauthorized();
            }

            // Rotation: every refresh kills the old token and issues a brand-new one.
            var newRefreshToken = _tokenService.CreateRefreshToken();
            var refreshExpiresAt = DateTime.UtcNow.AddDays(_configuration.GetValue<int>("Jwt:RefreshTokenDays"));

            existing.Revoked = DateTime.UtcNow;
            existing.ReplacedByToken = newRefreshToken;

            _context.RefreshTokens.Add(new RefreshToken
            {
                Token = newRefreshToken,
                UserId = user.Id,
                Created = DateTime.UtcNow,
                Expires = refreshExpiresAt
            });
            await _context.SaveChangesAsync();

            var roles = await _userManager.GetRolesAsync(user);
            var (accessToken, accessExpiresAt) = _tokenService.CreateToken(user, roles);

            return Results.Ok(new {
                user.Id, user.Email, roles,
                accessToken, accessExpiresAt,
                newRefreshToken, refreshExpiresAt
            });
        }
    }
}