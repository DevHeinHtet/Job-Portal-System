using JobPortalSystem.Application.Common.Dtos.Base;
using JobPortalSystem.Application.Common.Dtos.Users;
using MediatR;

namespace JobPortalSystem.Application.Features.Users.Queries.GetAllUsers
{
    public class GetUsersQuery : IRequest<Result<List<UserDto>>>
    {
    }
}
