using FileAnalysisService.Infrastructure.Data;
using FileAnalysisService.Infrastructure.FileStoring;
using FileAnalysisService.UseCases;
using FileAnalysisService.UseCases.FileStoring;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace FileAnalysisService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<FileAnalysisDbContext>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });
        services.AddScoped<IDataContext>(sp => sp.GetRequiredService<FileAnalysisDbContext>());
        services.AddHostedService<MigrationRunner>();

        services.AddOptions<FileStoringApiOptions>().BindConfiguration("FileStoringApi");
        services.AddRefitClient<IFileStoringApi>()
            .ConfigureHttpClient((serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<FileStoringApiOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            });
        services.AddScoped<IFileStoringClient, FileStoringClient>();

        return services;
    }
}
