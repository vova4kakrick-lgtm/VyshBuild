namespace FileStoringService.Models;

public sealed record Artifact
{
    public string FileName { get; }
    public string FilePath { get; }
    public long FileSize { get; }
    public Artifact(string fileName, string filePath, long fileSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(fileSize);
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException($"{nameof(fileName)} cannot be empty", nameof(fileName));
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException($"{nameof(filePath)} cannot be empty", nameof(filePath));
        FileName = fileName;
        FilePath = filePath;
        FileSize = fileSize;
    }
}
