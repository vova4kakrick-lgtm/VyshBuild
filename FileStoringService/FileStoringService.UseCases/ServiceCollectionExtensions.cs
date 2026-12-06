using FileStoringService.UseCases.Submissions.GetSubmission;
using FileStoringService.UseCases.Submissions.GetSubmissionFile;
using FileStoringService.UseCases.Submissions.SaveSubmission;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoringService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ISaveSubmissionRequestHandler, SaveSubmissionRequestHandler>();
        services.AddScoped<IGetSubmissionRequestHandler, GetSubmissionRequestHandler>();
        services.AddScoped<IGetSubmissionFileRequestHandler, GetSubmissionFileRequestHandler>();

        return services;
    }
}
