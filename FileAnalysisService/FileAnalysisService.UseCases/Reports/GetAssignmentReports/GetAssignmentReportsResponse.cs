namespace FileAnalysisService.UseCases.Reports.GetAssignmentReports;

public sealed record GetAssignmentReportsResponse(
    string AssignmentId,
    int Total,
    int Successful,
    int Failed,
    IReadOnlyList<AssignmentReportItem> Reports
);

public sealed record AssignmentReportItem(
    string StudentId,
    Guid SubmissionId,
    Guid ReportId,
    string FileName,
    bool IsSuccess,
    DateTimeOffset ReportedAt,
    int Attempts
);
