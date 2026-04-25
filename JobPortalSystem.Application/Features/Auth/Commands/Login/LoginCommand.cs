using FluentValidation;
using JobPortalSystem.Application.Common.Dtos.Auth;
using JobPortalSystem.Application.Common.Dtos.Base;
using MediatR;

namespace JobPortalSystem.Application.Features.Auth.Commands.Login
{
    public class LoginCommand : IRequest<Result<AuthResponseDto>>
    {
        public string Email { get; set; }
        public string Password { get; set; }

        public class Validator : AbstractValidator<LoginCommand>
        {
            public Validator()
            {
                RuleFor(x => x.Email)
                    .NotEmpty().WithMessage("Email is required")
                    .EmailAddress().WithMessage("Invalid email format");

                RuleFor(x => x.Password)
                    .NotEmpty().WithMessage("Password is required");
            }
        }
    }
}