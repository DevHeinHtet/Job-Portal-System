using JobPortalSystem.Application.Common.Dtos.Auth;
using JobPortalSystem.Application.Common.Dtos.Base;
using JobPortalSystem.Application.Common.Interfaces;
using JobPortalSystem.Domain.Abstractions;
using MediatR;

namespace JobPortalSystem.Application.Features.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IPasswordHasher _passwordHasher;

        public LoginCommandHandler(IUnitOfWork unitOfWork, IAuthService authService, IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _authService = authService;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (user is null)
                return Result<AuthResponseDto>.Failure("Invalid credentials");

            if (!user.IsActive)
                return Result<AuthResponseDto>.Failure("Your account has been deactivated");

            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
                return Result<AuthResponseDto>.Failure("Invalid credentials");

            var authResponse = await _authService.LoginAsync(user);

            user.SetLastLoginDate();
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<AuthResponseDto>.Success(authResponse);
        }
    }
}