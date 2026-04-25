using JobPortalSystem.Application.Common.Dtos.Auth;
using JobPortalSystem.Domain.Entities;

namespace JobPortalSystem.Application.Common.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(User user);
        Task<AuthResponseDto> LoginAsync(User user);
        //Task<bool> LogoutAsync(Guid userId);
        //Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
        //Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);
        //Task<bool> ValidateUserCredentialsAsync(string email, string password);
    }
}
