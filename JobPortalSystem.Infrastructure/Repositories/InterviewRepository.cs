using JobPortalSystem.Domain.Abstractions;
using JobPortalSystem.Domain.Entities;
using JobPortalSystem.Infrastructure.Persistence;

namespace JobPortalSystem.Infrastructure.Repositories
{
    public class InterviewRepository : GenericRepository<Interview>, IInterviewRepository
    {
        public InterviewRepository(ApplicationDBContext context) : base(context)
        {
        }
    }
}