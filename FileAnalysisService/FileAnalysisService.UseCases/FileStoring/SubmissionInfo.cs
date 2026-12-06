namespace FileAnalysisService.UseCases.FileStoring;

public sealed record SubmissionInfo(
    Guid SubmissionId,
    string StudentId,
    string AssignmentId,
    string FileName
);
