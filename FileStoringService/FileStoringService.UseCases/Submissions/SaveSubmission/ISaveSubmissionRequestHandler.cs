namespace FileStoringService.UseCases.Submissions.SaveSubmission;

public interface ISaveSubmissionRequestHandler
{
    Task<SaveSubmissionResponse> HandleAsync(SaveSubmissionRequest request, CancellationToken ct);
}
