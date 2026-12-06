namespace FileAnalysisService.Models;

public sealed class BuildReport
{
    public Guid Id { get; }
    public Guid SubmissionId { get; }

    public string StudentId { get; }
    public string AssignmentId { get; }
    public string FileName { get; }

    public DateTimeOffset ReportedAt { get; }

    private readonly List<CheckResult> _checks = new();
    public IReadOnlyList<CheckResult> Checks => _checks;

    public bool IsSuccess => Checks.All(c => c.IsPassed);

    public BuildReport(
        Guid id,
        Guid submissionId,
        string studentId,
        string assignmentId,
        string fileName,
        DateTimeOffset reportedAt,
        IEnumerable<CheckResult> checks)
    {
        if (id == Guid.Empty)
            throw new ArgumentException($"{nameof(id)} cannot be empty", nameof(id));
        if (submissionId == Guid.Empty)
            throw new ArgumentException($"{nameof(submissionId)} cannot be empty", nameof(submissionId));
        if (string.IsNullOrWhiteSpace(studentId))
            throw new ArgumentException($"{nameof(studentId)} cannot be empty", nameof(studentId));
        if (string.IsNullOrWhiteSpace(assignmentId))
            throw new ArgumentException($"{nameof(assignmentId)} cannot be empty", nameof(assignmentId));
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException($"{nameof(fileName)} cannot be empty", nameof(fileName));
        ArgumentNullException.ThrowIfNull(checks);

        var checkList = checks.ToList();
        if (checkList.Count == 0)
            throw new ArgumentException("Report must contain at least one check", nameof(checks));

        Id = id;
        SubmissionId = submissionId;
        StudentId = studentId;
        AssignmentId = assignmentId;
        FileName = fileName;
        ReportedAt = reportedAt;
        _checks.AddRange(checkList);
    }
    
    private BuildReport() { }
}
