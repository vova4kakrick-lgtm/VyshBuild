using System.IO.Compression;

namespace FileAnalysisService.UseCases.Checks;

public sealed class CheckContext
{
    public string FileName { get; }
    public long FileSize { get; }
    public IReadOnlyList<string>? ArchivePaths { get; }
    public string? ArchiveError { get; }
    public bool IsArchive => ArchivePaths is not null;
    private CheckContext(string fileName, long fileSize, IReadOnlyList<string>? paths, string? error)
    {
        FileName = fileName;
        FileSize = fileSize;
        ArchivePaths = paths;
        ArchiveError = error;
    }

    public static CheckContext Create(string fileName, byte[] content)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (content.Length == 0)
            return new CheckContext(fileName, 0, null, "файл пустой");
        
        try
        {
            using var zip = new ZipArchive(new MemoryStream(content), ZipArchiveMode.Read);
            var paths = zip.Entries
                .Where(e => !string.IsNullOrEmpty(e.Name))
                .Select(e => e.FullName)
                .ToList();
            return new CheckContext(fileName, content.Length, paths, null);
        }
        catch (InvalidDataException)
        {
            return new CheckContext(fileName, content.Length, null, "файл не является zip-архивом или повреждён");
        }
    }
}
