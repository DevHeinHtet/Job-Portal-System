using JobPortalSystem.Domain.Entities;
using System.Security.Claims;

namespace JobPortalSystem.Application.Common.Interfaces
{
    public interface ITokenService
    {
        string GenerateJwtToken(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
