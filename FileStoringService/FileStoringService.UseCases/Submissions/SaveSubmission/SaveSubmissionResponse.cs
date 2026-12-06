namespace FileStoringService.UseCases.Submissions.SaveSubmission;

public sealed record SaveSubmissionResponse(
    Guid SubmissionId,
    string StudentId,
    string AssignmentId,
    string FileName,
    long FileSize,
    DateTimeOffset SubmittedAt
);
