namespace FileAnalysisService.UseCases.Reports.GetSubmissionReport;

public interface IGetSubmissionReportRequestHandler
{
    BuildReportResponse? Handle(GetSubmissionReportRequest request);
}
