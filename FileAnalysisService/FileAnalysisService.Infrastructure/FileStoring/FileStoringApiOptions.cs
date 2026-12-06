namespace FileAnalysisService.Infrastructure.FileStoring;

internal sealed class FileStoringApiOptions
{
    public required string BaseUrl { get; set; }
    public int TimeoutSeconds { get; set; } = 10;
}
