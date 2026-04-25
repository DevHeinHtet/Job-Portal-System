using JobPortalSystem.Application.Common.Dtos.Jobs;
using JobPortalSystem.Domain.Abstractions;
using MediatR;

namespace JobPortalSystem.Application.Features.Jobs.Queries.GetAllJobs
{
    public class GetAllJobsHandler : IRequestHandler<GetAllJobsQuery, List<JobDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllJobsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<JobDto>> Handle(GetAllJobsQuery request, CancellationToken cancellationToken)
        {
            var jobs = await _unitOfWork.Jobs.GetAllAsync();

            return jobs.Select(job => new JobDto
            {
                Id = job.Id,
                EmployerId = job.EmployerId,
                Title = job.Title,
                Description = job.Description,
                City = job.Location.City,
                Country = job.Location.Country,
                Status = job.Status,
                ExpirationDate = job.ExpirationDate
            }).ToList();
        }
    }
}
