namespace FileAnalysisService.Infrastructure.FileStoring;

internal sealed record StoreSubmissionDto(
    Guid SubmissionId,
    string StudentId,
    string AssignmentId,
    string FileName,
    long FileSize,
    DateTimeOffset SubmittedAt
);
