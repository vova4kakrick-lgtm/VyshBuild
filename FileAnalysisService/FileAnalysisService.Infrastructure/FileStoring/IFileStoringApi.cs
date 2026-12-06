using Refit;

namespace FileAnalysisService.Infrastructure.FileStoring;

internal interface IFileStoringApi
{
    [Get("/submissions/{id}")]
    Task<StoreSubmissionDto> GetSubmissionAsync(Guid id, CancellationToken ct);

    [Get("/submissions/{id}/file")]
    Task<HttpContent> DownloadFileAsync(Guid id, CancellationToken ct);
}
