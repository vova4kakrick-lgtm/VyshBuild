using FileStoringService.Models;

namespace FileStoringService.UseCases;

public interface IDataContext
{
    IQueryable<Submission> Submissions { get; }

    void Add<TEntity>(TEntity entity) where TEntity : class;

    Task SaveChangesAsync(CancellationToken ct);
}
