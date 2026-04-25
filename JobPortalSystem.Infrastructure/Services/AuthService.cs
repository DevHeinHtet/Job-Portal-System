using JobPortalSystem.Application.Common.Dtos.Auth;
using JobPortalSystem.Application.Common.Interfaces;
using JobPortalSystem.Domain.Entities;

namespace JobPortalSystem.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly ITokenService _tokenService;
        private readonly ICacheService _cacheService;

        public AuthService(ITokenService tokenService, ICacheService cacheService)
        {
            _tokenService = tokenService;
            _cacheService = cacheService;
        }

        public async Task<AuthResponseDto> RegisterAsync(User user)
        {
            var token = _tokenService.GenerateJwtToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            var expiry = TimeSpan.FromDays(7);

            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiryDate = DateTime.Now.Add(expiry),
                CreatedAt = DateTime.Now
            };

            await _cacheService.SetAsync($"refresh_{refreshToken}", refreshTokenEntity, expiry);

            return new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                User = new UserDto(
                    user.Id,
                    user.Email,
                    user.FirstName,
                    user.LastName,
                    user.PhoneNumber,
                    user.Role)
            };
        }

        public async Task<AuthResponseDto> LoginAsync(User user)
        {
            var token = _tokenService.GenerateJwtToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            var expiry = TimeSpan.FromDays(7);

            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiryDate = DateTime.Now.Add(expiry),
                CreatedAt = DateTime.Now
            };

            await _cacheService.SetAsync($"refresh_{refreshToken}", refreshTokenEntity, expiry);

            return new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                User = new UserDto(
                    user.Id,
                    user.Email,
                    user.FirstName,
                    user.LastName,
                    user.PhoneNumber,
                    user.Role)
            };
        }

        //public async Task<bool> LogoutAsync(Guid userId)
        //{
        //    await RemoveRefreshTokenAsync(userId);

        //    await _cacheService.RemoveAsync($"user_{userId}");

        //    return true;
        //}

        //public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        //{
        //    var storedToken = await GetRefreshTokenAsync(refreshToken);
        //    if (storedToken == null || storedToken.ExpiryDate < DateTime.UtcNow)
        //    {
        //        throw new UnauthorizedAccessException("Invalid or expired refresh token");
        //    }

        //    //var user = await _unitOfWork.Users.GetByIdAsync(storedToken.UserId);
        //    //if (user == null || !user.IsActive)
        //    //    throw new UnauthorizedAccessException("User not found or inactive");

        //    var newToken = _tokenService.GenerateJwtToken(user);
        //    var newRefreshToken = _tokenService.GenerateRefreshToken();

        //    await UpdateRefreshTokenAsync(storedToken.UserId, newRefreshToken);

        //    return new AuthResponseDto
        //    {
        //        Token = newToken,
        //        RefreshToken = newRefreshToken,
        //        ExpiresAt = DateTime.UtcNow.AddMinutes(15),
        //        User = MapToUserDto(user)
        //    };
        //}

        //public async Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
        //{
        //    var user = await _unitOfWork.Users.GetByIdAsync(userId);
        //    if (user == null)
        //        return false;

        //    var isValidPassword = _passwordHasher.VerifyPassword(currentPassword, user.PasswordHash);
        //    if (!isValidPassword)
        //        return false;

        //    user.SetHashPassword(_passwordHasher.HashPassword(newPassword);
        //    _unitOfWork.Users.Update(user);
        //    await _unitOfWork.SaveChangesAsync();

        //    return true;
        //}

        //public async Task<bool> ValidateUserCredentialsAsync(string email, string password)
        //{
        //    var user = await _unitOfWork.Users.GetByEmailAsync(email);
        //    if (user == null || !user.IsActive)
        //        return false;

        //    return _passwordHasher.VerifyPassword(password, user.PasswordHash);
        //}

        //private async Task StoreRefreshTokenAsync(Guid userId, string refreshToken, TimeSpan? expiry = null)
        //{
        //    var refreshTokenEntity = new RefreshToken
        //    {
        //        Token = refreshToken,
        //        UserId = userId,
        //        ExpiryDate = DateTime.UtcNow.Add(expiry ?? TimeSpan.FromDays(7)),
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    await _cacheService.SetAsync($"refresh_{refreshToken}", refreshTokenEntity, expiry ?? TimeSpan.FromDays(7));
        //}

        //private Task<RefreshToken> GetRefreshTokenAsync(string refreshToken)
        //{
        //    return _cacheService.GetAsync<RefreshToken>($"refresh_{refreshToken}");
        //}

        //private Task RemoveRefreshTokenAsync(Guid userId)
        //{
        //    return Task.CompletedTask;
        //}

        //private Task UpdateRefreshTokenAsync(Guid userId, string newRefreshToken)
        //{
        //    return Task.CompletedTask;
        //}

        //private UserDto MapToUserDto(User user)
        //{
        //    return new UserDto(
        //        user.Id,
        //        user.Email,
        //        user.FirstName,
        //        user.LastName,
        //        user.PhoneNumber,
        //        user.Role);
        //}
    }
}
