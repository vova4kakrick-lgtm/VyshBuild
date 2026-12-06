using FileAnalysisService.Models;

namespace FileAnalysisService.UseCases;

public interface IDataContext
{
    IQueryable<BuildReport> Reports { get; }

    void Add<TEntity>(TEntity entity) where TEntity : class;

    Task SaveChangesAsync(CancellationToken ct);
}
