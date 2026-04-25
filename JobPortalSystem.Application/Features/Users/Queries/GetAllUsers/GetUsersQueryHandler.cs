using MediatR;
using JobPortalSystem.Application.Common.Dtos.Base;
using JobPortalSystem.Application.Common.Dtos.Users;
using JobPortalSystem.Domain.Abstractions;

namespace JobPortalSystem.Application.Features.Users.Queries.GetAllUsers
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<List<UserDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUsersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<UserDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _unitOfWork.Users.GetAllAsync();

            if (users == null || !users.Any())
                return Result<List<UserDto>>.Failure("No users found");

            var dtos = users.Select(u => new UserDto
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role,
                IsActive = u.IsActive,
                TwoFactorEnabled = u.TwoFactorEnabled
            }).ToList();

            return Result<List<UserDto>>.Success(dtos);
        }
    }
}
