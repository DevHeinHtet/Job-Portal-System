using JobPortalSystem.Domain.Abstractions;
using JobPortalSystem.Domain.Entities;
using JobPortalSystem.Infrastructure.Persistence;

namespace JobPortalSystem.Infrastructure.Repositories
{
    public class JobApplicationRepository : GenericRepository<JobApplication>, IJobApplicationRepository
    {
        public JobApplicationRepository(ApplicationDBContext context) : base(context)
        {
        }
    }
}