using System.Net;
using FileAnalysisService.UseCases.FileStoring;
using Refit;

namespace FileAnalysisService.Infrastructure.FileStoring;

internal sealed class FileStoringClient(IFileStoringApi api) : IFileStoringClient
{
    public async Task<SubmissionInfo?> GetSubmissionAsync(Guid submissionId, CancellationToken ct)
    {
        try
        {
            var dto = await api.GetSubmissionAsync(submissionId, ct);
            return new SubmissionInfo(dto.SubmissionId, dto.StudentId, dto.AssignmentId, dto.FileName);
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (Exception ex) when (IsUnavailable(ex, ct))
        {
            throw new StoreUnavailableException("File Storing Service недоступен", ex);
        }
    }

    public async Task<byte[]> DownloadFileAsync(Guid submissionId, CancellationToken ct)
    {
        try
        {
            using var content = await api.DownloadFileAsync(submissionId, ct);
            return await content.ReadAsByteArrayAsync(ct);
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            throw new StoreUnavailableException("Файл сдачи не найден в File Storing Service", ex);
        }
        catch (Exception ex) when (IsUnavailable(ex, ct))
        {
            throw new StoreUnavailableException("File Storing Service недоступен", ex);
        }
    }
    
    private static bool IsUnavailable(Exception ex, CancellationToken ct)
    {
        if (ex is HttpRequestException)
            return true;
        if (ex is TaskCanceledException)
            return !ct.IsCancellationRequested;
        if (ex is ApiException api)
            return (int)api.StatusCode >= 500;
        return false;
    }
}
