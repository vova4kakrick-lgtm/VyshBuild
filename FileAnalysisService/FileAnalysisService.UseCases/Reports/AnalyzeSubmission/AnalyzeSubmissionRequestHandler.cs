using FileAnalysisService.Models;
using FileAnalysisService.UseCases.Checks;
using FileAnalysisService.UseCases.FileStoring;
using Microsoft.Extensions.Logging;

namespace FileAnalysisService.UseCases.Reports.AnalyzeSubmission;

internal sealed class AnalyzeSubmissionRequestHandler(
    IFileStoringClient fileStoring,
    IEnumerable<IBuildCheck> checks,
    IDataContext db,
    TimeProvider timeProvider,
    ILoggerFactory loggerFactory) : IAnalyzeSubmissionRequestHandler
{
    private readonly ILogger _buildLog = loggerFactory.CreateLogger("Build");

    public async Task<BuildReportResponse?> HandleAsync(AnalyzeSubmissionRequest request, CancellationToken ct)
    {
        var submission = await fileStoring.GetSubmissionAsync(request.SubmissionId, ct);
        if (submission is null)
            return null;

        var content = await fileStoring.DownloadFileAsync(request.SubmissionId, ct);

        var context = CheckContext.Create(submission.FileName, content);
        var results = checks.Select(check => check.Run(context)).ToList();

        var report = new BuildReport(
            Guid.NewGuid(),
            submission.SubmissionId,
            submission.StudentId,
            submission.AssignmentId,
            submission.FileName,
            timeProvider.GetUtcNow(),
            results);

        db.Add(report);
        await db.SaveChangesAsync(ct);

        WriteBuildLog(report);

        return report.ToDto();
    }

    private void WriteBuildLog(BuildReport report)
    {
        _buildLog.LogInformation("Build {SubmissionId} | {StudentId} / {AssignmentId} / {FileName}",
            report.SubmissionId, report.StudentId, report.AssignmentId, report.FileName);

        foreach (var check in report.Checks)
        {
            if (check.IsPassed)
                _buildLog.LogInformation("  OK {Check}: {Message}", check.Name, check.Message);
            else
                _buildLog.LogWarning("  FAIL {Check}: {Message}", check.Name, check.Message);
        }

        var passed = report.Checks.Count(c => c.IsPassed);
        if (report.IsSuccess)
            _buildLog.LogInformation("Build {SubmissionId} SUCCESS ({Passed}/{Total})",
                report.SubmissionId, passed, report.Checks.Count);
        else
            _buildLog.LogError("Build {SubmissionId} FAILED ({Passed}/{Total})",
                report.SubmissionId, passed, report.Checks.Count);
    }
}
