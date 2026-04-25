using JobPortalSystem.Domain.Abstractions;
using JobPortalSystem.Domain.Entities;
using JobPortalSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDBContext context) : base(context)
        {
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Set<User>().FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}