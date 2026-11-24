using Clinisys.Data;
using Clinisys.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using System.Runtime;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Clinisys.Auth
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration? _config;
        private readonly ClinisysDbContext _context;

        public TokenService(IConfiguration? config, ClinisysDbContext context)
        {
            _config = config;
            _context = context;
        }

        public (string Token, DateTime ExpiresAt) CreateToken(IdentityUser user, IEnumerable<string> roles)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(120);

            // Claims are the pieces of information we store inside the token.
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email!),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // One "role" claim per role the user has.
            claims.AddRange(roles.Select(role => new Claim("role", role)));

            SymmetricSecurityKey signingKey = new(Encoding.UTF8.GetBytes(_config["Jwt:Issuer"]));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expiresAt,
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = credentials
            };

            var handler = new JsonWebTokenHandler();
            var token = handler.CreateToken(descriptor);

            return (token, expiresAt);
        }

        public string CreateRefreshToken()
        {
            // A refresh token is just a large cryptographically-random value.
            // RandomNumberGenerator replaces the obsolete RNGCryptoServiceProvider.
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(randomBytes);
        }

        public async Task RevokeAllActiveTokensAsync(string userId)
        {
            List<RefreshToken> activeTokens = await _context.RefreshTokens
                .Where(t => t.UserId == userId && t.Revoked == null).ToListAsync();

            foreach (var token in activeTokens)
            {
                token.Revoked = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

        }

        public bool HasSuscription(string clinicId) { 
            var suscription = _context.ClinicSuscriptions
                .FirstAsync(a  => a.ClinicId == clinicId && a.ExpireDate > DateTime.Now);

            if(suscription == null)
                return false;

            return true;
        }
    }
}
    