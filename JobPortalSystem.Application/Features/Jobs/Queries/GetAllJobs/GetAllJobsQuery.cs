using JobPortalSystem.Application.Common.Dtos.Jobs;
using MediatR;

namespace JobPortalSystem.Application.Features.Jobs.Queries.GetAllJobs
{
    public record GetAllJobsQuery() : IRequest<List<JobDto>>;
}
