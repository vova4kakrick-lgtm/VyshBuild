using FileStoringService.UseCases.Submissions.GetSubmission;
using FileStoringService.UseCases.Submissions.GetSubmissionFile;
using FileStoringService.UseCases.Submissions.SaveSubmission;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace FileStoringService.Presentation.Endpoints;

public static class SubmissionsEndpoints
{
    public static WebApplication MapSubmissionsEndpoints(this WebApplication app)
    {
        app.MapGroup("/submissions")
            .WithTags("Submissions")
            .MapSaveSubmission()
            .MapGetSubmission()
            .MapGetSubmissionFile();

        return app;
    }

    private static RouteGroupBuilder MapSaveSubmission(this RouteGroupBuilder group)
    {
        group.MapPost("", async (
                [FromForm] string studentId,
                [FromForm] string assignmentId,
                IFormFile file,
                ISaveSubmissionRequestHandler handler,
                CancellationToken ct) =>
            {
                await using var stream = file.OpenReadStream();
                var request = new SaveSubmissionRequest(studentId, assignmentId, file.FileName, file.Length, stream);

                try
                {
                    var response = await handler.HandleAsync(request, ct);
                    return Results.Created($"/submissions/{response.SubmissionId}", response);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .DisableAntiforgery()
            .WithName("SaveSubmission")
            .WithSummary("Save a submission")
            .WithDescription("Stores the uploaded file and records the submission (student, assignment, time)");

        return group;
    }

    private static RouteGroupBuilder MapGetSubmission(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", (Guid id, IGetSubmissionRequestHandler handler) =>
            {
                var response = handler.Handle(id);
                return response is null
                    ? Results.NotFound(new { error = $"Submission {id} not found" })
                    : Results.Ok(response);
            })
            .WithName("GetSubmission")
            .WithSummary("Get submission metadata")
            .WithDescription("Returns who/when/which assignment and file info, without the file content");

        return group;
    }

    private static RouteGroupBuilder MapGetSubmissionFile(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}/file", (Guid id, IGetSubmissionFileRequestHandler handler) =>
            {
                try
                {
                    var response = handler.Handle(id);
                    return response is null
                        ? Results.NotFound(new { error = $"Submission {id} not found" })
                        : Results.File(response.Content, "application/octet-stream", response.FileName);
                }
                catch (FileNotFoundException)
                {
                    return Results.NotFound(new { error = $"File of submission {id} is missing in storage" });
                }
            })
            .WithName("GetSubmissionFile")
            .WithSummary("Download submission file")
            .WithDescription("Returns the stored file content");

        return group;
    }
}
