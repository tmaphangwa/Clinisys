using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Runtime;
using System.Security.Claims;
using System.Text;

namespace Clinisys.Auth
{
    public class TokenSevice
    {
        private readonly IConfiguration? _config;

        public TokenSevice(IConfiguration? config)
        {
            _config = config;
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
    }
}
