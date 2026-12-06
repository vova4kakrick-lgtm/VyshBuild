namespace FileAnalysisService.UseCases.Reports.GetAssignmentReports;

internal sealed class GetAssignmentReportsRequestHandler(IDataContext db) : IGetAssignmentReportsRequestHandler
{
    public GetAssignmentReportsResponse Handle(GetAssignmentReportsRequest request)
    {
        var assignmentId = request.AssignmentId.Trim();

        var reports = db.Reports
            .Where(r => r.AssignmentId == assignmentId)
            .ToList();

        var items = reports
            .GroupBy(r => r.StudentId)
            .Select(group =>
            {
                var latest = group.OrderByDescending(r => r.ReportedAt).First();
                var attempts = group.Select(r => r.SubmissionId).Distinct().Count();
                return new AssignmentReportItem(
                    latest.StudentId,
                    latest.SubmissionId,
                    latest.Id,
                    latest.FileName,
                    latest.IsSuccess,
                    latest.ReportedAt,
                    attempts);
            })
            .OrderBy(item => item.StudentId)
            .ToList();

        var successful = items.Count(item => item.IsSuccess);

        return new GetAssignmentReportsResponse(
            assignmentId,
            items.Count,
            successful,
            items.Count - successful,
            items);
    }
}
