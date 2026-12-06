namespace FileStoringService.UseCases.Submissions.GetSubmission;

public sealed record GetSubmissionResponse(
    Guid SubmissionId,
    string StudentId,
    string AssignmentId,
    string FileName,
    long FileSize,
    DateTimeOffset SubmittedAt
);
