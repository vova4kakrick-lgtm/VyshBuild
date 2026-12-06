namespace FileAnalysisService.UseCases.Reports.GetAssignmentReports;

public interface IGetAssignmentReportsRequestHandler
{
    GetAssignmentReportsResponse Handle(GetAssignmentReportsRequest request);
}
