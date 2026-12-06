namespace FileStoringService.UseCases.Submissions.GetSubmissionFile;

public sealed record GetSubmissionFileResponse(
    string FileName,
    long FileSize,
    Stream Content
);
