namespace FileStoringService.UseCases.Submissions.GetSubmission;

public interface IGetSubmissionRequestHandler
{
    GetSubmissionResponse? Handle(Guid submissionId);
}
