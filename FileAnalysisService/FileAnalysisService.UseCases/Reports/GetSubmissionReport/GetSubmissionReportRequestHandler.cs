namespace FileAnalysisService.UseCases.Reports.GetSubmissionReport;

internal sealed class GetSubmissionReportRequestHandler(IDataContext db) : IGetSubmissionReportRequestHandler
{
    public BuildReportResponse? Handle(GetSubmissionReportRequest request)
    {
        var report = db.Reports
            .Where(r => r.SubmissionId == request.SubmissionId)
            .OrderByDescending(r => r.ReportedAt)
            .FirstOrDefault();

        return report?.ToDto();
    }
}
