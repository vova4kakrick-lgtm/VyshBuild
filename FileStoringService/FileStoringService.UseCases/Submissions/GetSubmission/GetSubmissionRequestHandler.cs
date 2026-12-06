namespace FileStoringService.UseCases.Submissions.GetSubmission;

internal sealed class GetSubmissionRequestHandler(IDataContext db) : IGetSubmissionRequestHandler
{
    public GetSubmissionResponse? Handle(Guid submissionId)
    {
        var submission = db.Submissions.SingleOrDefault(s => s.Id == submissionId);
        if (submission is null)
            return null;

        return new GetSubmissionResponse(
            submission.Id,
            submission.StudentId.Value,
            submission.AssignmentId.Value,
            submission.Artifact.FileName,
            submission.Artifact.FileSize,
            submission.SubmittedAt);
    }
}
