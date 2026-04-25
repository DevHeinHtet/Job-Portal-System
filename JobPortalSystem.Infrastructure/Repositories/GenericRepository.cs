using Microsoft.EntityFrameworkCore;
using JobPortalSystem.Domain.Abstractions;
using JobPortalSystem.Infrastructure.Persistence;
using JobPortalSystem.Domain.Primitives;

namespace JobPortalSystem.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : DomainEntity
{
    protected readonly ApplicationDBContext _context;

    public GenericRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<T> GetByIdAsync(Guid id) => await _context.Set<T>().FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync() => await _context.Set<T>().ToListAsync();

    public async Task AddAsync(T entity) => await _context.Set<T>().AddAsync(entity);

    public void Update(T entity) => _context.Set<T>().Update(entity);

    public void Delete(T entity) => _context.Set<T>().Remove(entity);

    public async Task<int> CountAsync() => await _context.Set<T>().CountAsync();
}
