using JobPortalSystem.Domain.Entities;

namespace JobPortalSystem.Domain.Abstractions
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
    }
}
