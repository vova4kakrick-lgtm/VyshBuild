namespace FileAnalysisService.Models;

public sealed record CheckResult
{
    public string Name { get; }
    public bool IsPassed { get; }
    public string Message { get; }

    public CheckResult(string name, bool isPassed, string? message)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Check name cannot be empty", nameof(name));
        if (!isPassed && string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Failed check must explain the reason", nameof(message));
        
        Name = name;
        IsPassed = isPassed;
        Message = message ?? "";
    }
}