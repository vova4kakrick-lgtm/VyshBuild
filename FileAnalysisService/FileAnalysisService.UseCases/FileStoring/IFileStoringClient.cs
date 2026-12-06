namespace FileAnalysisService.UseCases.FileStoring;

public interface IFileStoringClient
{
    Task<SubmissionInfo?> GetSubmissionAsync(Guid submissionId, CancellationToken ct);

    Task<byte[]> DownloadFileAsync(Guid submissionId, CancellationToken ct);
}
