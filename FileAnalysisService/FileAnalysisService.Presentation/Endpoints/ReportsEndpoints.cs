using FileAnalysisService.UseCases.FileStoring;
using FileAnalysisService.UseCases.Reports.AnalyzeSubmission;
using FileAnalysisService.UseCases.Reports.GetAssignmentReports;
using FileAnalysisService.UseCases.Reports.GetSubmissionReport;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FileAnalysisService.Presentation.Endpoints;

public static class ReportsEndpoints
{
    public static WebApplication MapReportsEndpoints(this WebApplication app)
    {
        app.MapGroup("")
            .WithTags("Reports")
            .MapAnalyzeSubmission()
            .MapGetSubmissionReport()
            .MapGetAssignmentReports();

        return app;
    }

    private static RouteGroupBuilder MapAnalyzeSubmission(this RouteGroupBuilder group)
    {
        group.MapPost("/analyses", async (
                AnalyzeSubmissionRequest request,
                IAnalyzeSubmissionRequestHandler handler,
                CancellationToken ct) =>
            {
                try
                {
                    var response = await handler.HandleAsync(request, ct);
                    return response is null
                        ? Results.NotFound(new { error = $"Submission {request.SubmissionId} not found" })
                        : Results.Created($"/submissions/{response.SubmissionId}/report", response);
                }
                catch (StoreUnavailableException ex)
                {
                    return Results.Json(new { error = ex.Message }, statusCode: StatusCodes.Status503ServiceUnavailable);
                }
            })
            .WithName("AnalyzeSubmission")
            .WithSummary("Analyze a submission")
            .WithDescription("Downloads the submission from File Storing Service, runs build checks and saves the report");

        return group;
    }

    private static RouteGroupBuilder MapGetSubmissionReport(this RouteGroupBuilder group)
    {
        group.MapGet("/submissions/{id:guid}/report", (Guid id, IGetSubmissionReportRequestHandler handler) =>
            {
                var response = handler.Handle(new GetSubmissionReportRequest(id));
                return response is null
                    ? Results.NotFound(new { error = $"Report for submission {id} not found" })
                    : Results.Ok(response);
            })
            .WithName("GetSubmissionReport")
            .WithSummary("Get submission report")
            .WithDescription("Returns the latest build report of the submission");

        return group;
    }

    private static RouteGroupBuilder MapGetAssignmentReports(this RouteGroupBuilder group)
    {
        group.MapGet("/assignments/{assignmentId}/reports", (string assignmentId, IGetAssignmentReportsRequestHandler handler) =>
            {
                var response = handler.Handle(new GetAssignmentReportsRequest(assignmentId));
                return Results.Ok(response);
            })
            .WithName("GetAssignmentReports")
            .WithSummary("Get assignment summary")
            .WithDescription("Returns the latest report of each student for the assignment");

        return group;
    }
}
