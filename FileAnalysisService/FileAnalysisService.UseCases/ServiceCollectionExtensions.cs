using FileAnalysisService.UseCases.Checks;
using FileAnalysisService.UseCases.Reports.AnalyzeSubmission;
using FileAnalysisService.UseCases.Reports.GetAssignmentReports;
using FileAnalysisService.UseCases.Reports.GetSubmissionReport;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysisService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddSingleton<IBuildCheck, NotEmptyCheck>();
        services.AddSingleton<IBuildCheck, ZipArchiveCheck>();
        services.AddSingleton<IBuildCheck, ProjectFileCheck>();
        services.AddSingleton<IBuildCheck, EntryPointCheck>();
        services.AddSingleton<IBuildCheck, NotOnlyDocsCheck>();

        services.AddScoped<IAnalyzeSubmissionRequestHandler, AnalyzeSubmissionRequestHandler>();
        services.AddScoped<IGetSubmissionReportRequestHandler, GetSubmissionReportRequestHandler>();
        services.AddScoped<IGetAssignmentReportsRequestHandler, GetAssignmentReportsRequestHandler>();

        return services;
    }
}
