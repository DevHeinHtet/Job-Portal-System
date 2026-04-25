using JobPortalSystem.Application.Common.Dtos.Base;
using MediatR;

namespace JobPortalSystem.Application.Features.Jobs.Commands.CreateJob
{
    public record CreateJobCommand(
        string Title,
        string Description,
        string City,
        string State,
        string Country,
        DateTime ExpirationDate
    ) : IRequest<Result<Guid>>;
}
