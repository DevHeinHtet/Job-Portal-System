using JobPortalSystem.Domain.Abstractions;
using JobPortalSystem.Infrastructure.Persistence;

namespace JobPortalSystem.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDBContext _context;
    public ICategoryRepository Categories { get; }
    public IUserRepository Users { get; }
    public IJobRepository Jobs { get; }
    public IJobApplicationRepository Applications { get; }
    public IInterviewRepository Interviews { get; }

    public UnitOfWork(ApplicationDBContext context, ICategoryRepository categories, IUserRepository users, IJobRepository jobs, IJobApplicationRepository applications, IInterviewRepository interviews)
    {
        _context = context;
        Categories = categories;
        Users = users;
        Jobs = jobs;
        Applications = applications;
        Interviews = interviews;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
