namespace FileStoringService.UseCases.Submissions.GetSubmissionFile;

internal sealed class GetSubmissionFileRequestHandler(
    IDataContext db,
    IFileStorage fileStorage) : IGetSubmissionFileRequestHandler
{
    public GetSubmissionFileResponse? Handle(Guid submissionId)
    {
        var submission = db.Submissions.SingleOrDefault(s => s.Id == submissionId);
        if (submission is null)
            return null;

        var content = fileStorage.OpenRead(submission.Artifact.FilePath);

        return new GetSubmissionFileResponse(
            submission.Artifact.FileName,
            submission.Artifact.FileSize,
            content);
    }
}
