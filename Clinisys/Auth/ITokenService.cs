using Microsoft.AspNetCore.Identity;

namespace Clinisys.Auth
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateToken(IdentityUser user, IEnumerable<string> roles);
        string CreateRefreshToken();
        Task RevokeAllActiveTokensAsync(string userId);

        bool HasSuscription(string clinicId);

    }
}
