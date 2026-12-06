using FileStoringService.Models;
using FileStoringService.UseCases;
using Microsoft.EntityFrameworkCore;

namespace FileStoringService.Infrastructure.Data;

internal sealed class FileStoringDbContext(DbContextOptions<FileStoringDbContext> options)
    : DbContext(options), IDataContext
{
    IQueryable<Submission> IDataContext.Submissions => Set<Submission>();
    void IDataContext.Add<TEntity>(TEntity entity) => Set<TEntity>().Add(entity);
    Task IDataContext.SaveChangesAsync(CancellationToken ct) => base.SaveChangesAsync(ct);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Submission>(builder =>
        {
            builder.ToTable("submissions");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.StudentId)
                .HasConversion(v => v.Value, v => new StudentId(v))
                .HasColumnName("student_id")
                .IsRequired();

            builder.Property(s => s.AssignmentId)
                .HasConversion(v => v.Value, v => new AssignmentId(v))
                .HasColumnName("assignment_id")
                .IsRequired();

            builder.Property(s => s.SubmittedAt).HasColumnName("submitted_at");

            builder.OwnsOne(s => s.Artifact, artifact =>
            {
                artifact.Property(a => a.FileName).HasColumnName("file_name").IsRequired();
                artifact.Property(a => a.FilePath).HasColumnName("file_path").IsRequired();
                artifact.Property(a => a.FileSize).HasColumnName("file_size");
            });

            builder.HasIndex(s => s.AssignmentId);
        });
    }
}
