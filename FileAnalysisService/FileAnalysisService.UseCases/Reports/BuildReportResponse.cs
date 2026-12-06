namespace FileAnalysisService.UseCases.Reports;

public sealed record BuildReportResponse(
    Guid ReportId,
    Guid SubmissionId,
    string StudentId,
    string AssignmentId,
    string FileName,
    bool IsSuccess,
    DateTimeOffset ReportedAt,
    IReadOnlyList<CheckResultDto> Checks
);

public sealed record CheckResultDto(
    string Name,
    bool IsPassed,
    string Message
);
