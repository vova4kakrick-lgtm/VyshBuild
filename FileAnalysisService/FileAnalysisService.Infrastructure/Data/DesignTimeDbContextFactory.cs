using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FileAnalysisService.Infrastructure.Data;

internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<FileAnalysisDbContext>
{
    public FileAnalysisDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<FileAnalysisDbContext>()
            .UseNpgsql("Server=127.0.0.1;Port=5432;Database=design;User Id=design;Password=design;")
            .Options;

        return new FileAnalysisDbContext(options);
    }
}
