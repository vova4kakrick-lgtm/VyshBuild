namespace FileStoringService.UseCases.Submissions.GetSubmissionFile;

public interface IGetSubmissionFileRequestHandler
{
    GetSubmissionFileResponse? Handle(Guid submissionId);
}
