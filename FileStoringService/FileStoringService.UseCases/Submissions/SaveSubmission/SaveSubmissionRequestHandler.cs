using FileStoringService.Models;

namespace FileStoringService.UseCases.Submissions.SaveSubmission;

internal sealed class SaveSubmissionRequestHandler(
    IDataContext db,
    IFileStorage fileStorage,
    TimeProvider timeProvider) : ISaveSubmissionRequestHandler
{
    public async Task<SaveSubmissionResponse> HandleAsync(SaveSubmissionRequest request, CancellationToken ct)
    {
        var studentId = new StudentId(request.StudentId);
        var assignmentId = new AssignmentId(request.AssignmentId);

        var filePath = Guid.NewGuid().ToString("N");
        var artifact = new Artifact(request.FileName, filePath, request.FileSize);

        await fileStorage.SaveAsync(filePath, request.Content, ct);

        var submission = new Submission(
            Guid.NewGuid(),
            studentId,
            assignmentId,
            timeProvider.GetUtcNow(),
            artifact);

        try
        {
            db.Add(submission);
            await db.SaveChangesAsync(ct);
        }
        catch
        {
            fileStorage.Delete(filePath);
            throw;
        }

        return new SaveSubmissionResponse(
            submission.Id,
            submission.StudentId.Value,
            submission.AssignmentId.Value,
            submission.Artifact.FileName,
            submission.Artifact.FileSize,
            submission.SubmittedAt);
    }
}
