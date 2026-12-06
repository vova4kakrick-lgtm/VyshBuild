namespace FileStoringService.Models;

public sealed class Submission
{
    public Guid Id { get; }
    public StudentId StudentId { get; }
    public AssignmentId AssignmentId { get; }
    public DateTimeOffset SubmittedAt { get; }
    public Artifact Artifact { get; }

    public Submission(Guid id, StudentId studentId, AssignmentId assignmentId,
        DateTimeOffset submittedAt, Artifact artifact)
    {
        if (id == Guid.Empty)
            throw new ArgumentException($"{nameof(id)} cannot be empty", nameof(id));
        Id = id;
        StudentId = studentId ?? throw new ArgumentException($"{nameof(studentId)} cannot be null", nameof(studentId));
        AssignmentId = assignmentId ?? throw new ArgumentException($"{nameof(assignmentId)} cannot be null", nameof(assignmentId));
        SubmittedAt = submittedAt;
        Artifact = artifact ?? throw new ArgumentException($"{nameof(artifact)} cannot be null", nameof(artifact));
    }
    
    private Submission() { }
}
