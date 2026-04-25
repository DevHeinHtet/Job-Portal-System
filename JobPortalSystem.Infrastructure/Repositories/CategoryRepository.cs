using JobPortalSystem.Domain.Abstractions;
using JobPortalSystem.Domain.Entities;
using JobPortalSystem.Infrastructure.Persistence;

namespace JobPortalSystem.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDBContext context) : base(context)
        {
        }
    }
}