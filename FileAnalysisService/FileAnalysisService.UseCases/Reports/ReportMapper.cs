using FileAnalysisService.Models;

namespace FileAnalysisService.UseCases.Reports;

internal static class ReportMapper
{
    public static BuildReportResponse ToDto(this BuildReport report) =>
        new(
            report.Id,
            report.SubmissionId,
            report.StudentId,
            report.AssignmentId,
            report.FileName,
            report.IsSuccess,
            report.ReportedAt,
            report.Checks.Select(c => new CheckResultDto(c.Name, c.IsPassed, c.Message)).ToList());
}
