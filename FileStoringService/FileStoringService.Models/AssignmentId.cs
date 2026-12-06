namespace FileStoringService.Models;

public sealed record AssignmentId
{ 
    public string Value { get; }
    public AssignmentId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(value));
        var trimmed  = value.Trim();
        if (trimmed.Length > 50)
            throw new ArgumentException("Value cannot be longer than 50 characters.", nameof(value));
        Value = trimmed;
    }
    public override string ToString() => Value;
}
