using JobPortalSystem.Domain.Primitives;

namespace JobPortalSystem.Domain.Abstractions;

public interface IGenericRepository<T> where T : DomainEntity
{
    Task<T> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<int> CountAsync();
}