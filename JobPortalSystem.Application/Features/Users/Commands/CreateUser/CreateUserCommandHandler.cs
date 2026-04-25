using AutoMapper;
using JobPortalSystem.Application.Common.Dtos.Base;
using JobPortalSystem.Application.Common.Dtos.Users;
using JobPortalSystem.Application.Common.Interfaces;
using JobPortalSystem.Domain.Abstractions;
using JobPortalSystem.Domain.Entities;
using MediatR;

namespace JobPortalSystem.Application.Features.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserDto>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;

        public CreateUserCommandHandler(IMapper mapper, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (existingUser is not null)
                return Result<UserDto>.Failure("Email already exists");

            var passwordHash = _passwordHasher.HashPassword(request.Password);

            var user = User.Create(
                request.Email,
                passwordHash,
                request.FirstName,
                request.LastName,
                request.PhoneNumber,
                request.Role
            );

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var userDto = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                IsActive = user.IsActive,
                TwoFactorEnabled = user.TwoFactorEnabled
            };

            return Result<UserDto>.Success(userDto);
        }
    }
}
