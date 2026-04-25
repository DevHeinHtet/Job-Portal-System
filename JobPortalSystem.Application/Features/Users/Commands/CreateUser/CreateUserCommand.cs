using FluentValidation;
using JobPortalSystem.Application.Common.Dtos.Base;
using JobPortalSystem.Application.Common.Dtos.Users;
using JobPortalSystem.Application.Features.Auth.Commands.Registeration;
using JobPortalSystem.Domain.Enums;
using MediatR;

namespace JobPortalSystem.Application.Features.Users.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<Result<UserDto>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public UserRole Role { get; set; }

        public class Validator : AbstractValidator<RegisterCommand>
        {
            public Validator()
            {
                RuleFor(x => x.Email)
                    .NotEmpty().WithMessage("Email is required")
                    .EmailAddress().WithMessage("Invalid email format");

                RuleFor(x => x.Password)
                    .NotEmpty().WithMessage("Password is required")
                    .MinimumLength(6).WithMessage("Password must be at least 6 characters");

                RuleFor(x => x.FirstName)
                    .NotEmpty().WithMessage("First name is required")
                    .MaximumLength(50);

                RuleFor(x => x.LastName)
                    .NotEmpty().WithMessage("Last name is required")
                    .MaximumLength(50);

                RuleFor(x => x.PhoneNumber)
                    .NotEmpty().WithMessage("Phone number is required");
            }
        }
    }
}
