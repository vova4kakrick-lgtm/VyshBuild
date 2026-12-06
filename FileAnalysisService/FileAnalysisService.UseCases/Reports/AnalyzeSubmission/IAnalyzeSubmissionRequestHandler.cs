namespace FileAnalysisService.UseCases.Reports.AnalyzeSubmission;

public interface IAnalyzeSubmissionRequestHandler
{
    Task<BuildReportResponse?> HandleAsync(AnalyzeSubmissionRequest request, CancellationToken ct);
}
