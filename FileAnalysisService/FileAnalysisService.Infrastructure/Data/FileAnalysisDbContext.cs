using FileAnalysisService.Models;
using FileAnalysisService.UseCases;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysisService.Infrastructure.Data;

internal sealed class FileAnalysisDbContext(DbContextOptions<FileAnalysisDbContext> options)
    : DbContext(options), IDataContext
{
    IQueryable<BuildReport> IDataContext.Reports => Set<BuildReport>();
    void IDataContext.Add<TEntity>(TEntity entity) => Set<TEntity>().Add(entity);
    Task IDataContext.SaveChangesAsync(CancellationToken ct) => base.SaveChangesAsync(ct);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BuildReport>(builder =>
        {
            builder.ToTable("reports");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.SubmissionId).HasColumnName("submission_id");
            builder.Property(r => r.StudentId).HasColumnName("student_id").IsRequired();
            builder.Property(r => r.AssignmentId).HasColumnName("assignment_id").IsRequired();
            builder.Property(r => r.FileName).HasColumnName("file_name").IsRequired();
            builder.Property(r => r.ReportedAt).HasColumnName("reported_at");

            builder.Ignore(r => r.IsSuccess);

            builder.OwnsMany(r => r.Checks, check =>
            {
                check.ToTable("report_checks");
                check.WithOwner().HasForeignKey("report_id");
                check.Property<int>("id");
                check.HasKey("id");
                check.Property(c => c.Name).HasColumnName("name").IsRequired();
                check.Property(c => c.IsPassed).HasColumnName("is_passed");
                check.Property(c => c.Message).HasColumnName("message").IsRequired();
            });
            builder.Navigation(r => r.Checks).UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(r => r.SubmissionId);
            builder.HasIndex(r => r.AssignmentId);
        });
    }
}
