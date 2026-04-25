using JobPortalSystem.Application.Common.Dtos.Auth;
using JobPortalSystem.Application.Common.Dtos.Base;
using JobPortalSystem.Application.Common.Interfaces;
using JobPortalSystem.Domain.Abstractions;
using JobPortalSystem.Domain.Entities;
using MediatR;

namespace JobPortalSystem.Application.Features.Auth.Commands.Registeration
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterCommandHandler(IUnitOfWork unitOfWork, IAuthService authService, IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _authService = authService;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<AuthResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (existingUser is not null)
                return Result<AuthResponseDto>.Failure("User with this email already exists");

            var user =  User.Create(
                request.Email, 
                _passwordHasher.HashPassword(request.Password),
                request.FirstName,
                request.LastName,
                request.PhoneNumber,
                request.UserRole);

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var authResponse = await _authService.RegisterAsync(user);

            return Result<AuthResponseDto>.Success(authResponse);
        }
    }
}