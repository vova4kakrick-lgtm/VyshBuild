using FileStoringService.UseCases;
using Microsoft.Extensions.Options;

namespace FileStoringService.Infrastructure.Storage;

internal sealed class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage(IOptions<FileStorageOptions> options)
    {
        _rootPath = options.Value.RootPath;
        if (!Directory.Exists(_rootPath))
            Directory.CreateDirectory(_rootPath);
    }

    public async Task SaveAsync(string filePath, Stream content, CancellationToken ct)
    {
        await using var file = File.Create(Path.Combine(_rootPath, filePath));
        await content.CopyToAsync(file, ct);
    }

    public Stream OpenRead(string filePath) => File.OpenRead(Path.Combine(_rootPath, filePath));

    public void Delete(string filePath)
    {
        if (File.Exists(Path.Combine(_rootPath, filePath)))
            File.Delete(Path.Combine(_rootPath, filePath));
    }
}
