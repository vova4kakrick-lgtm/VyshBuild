namespace FileStoringService.UseCases.Submissions.SaveSubmission;

public sealed record SaveSubmissionRequest(
    string StudentId,
    string AssignmentId,
    string FileName,
    long FileSize,
    Stream Content
);
