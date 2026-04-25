using JobPortalSystem.Domain.Entities;

namespace JobPortalSystem.Domain.Abstractions;

public interface IUnitOfWork : IDisposable
{
    ICategoryRepository Categories { get; }
    IUserRepository Users { get; }
    IJobRepository Jobs { get; }
    IJobApplicationRepository Applications { get; }
    IInterviewRepository Interviews { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}