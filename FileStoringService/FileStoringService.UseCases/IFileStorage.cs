namespace FileStoringService.UseCases;

public interface IFileStorage
{
    Task SaveAsync(string filePath, Stream content, CancellationToken ct);

    Stream OpenRead(string filePath);

    void Delete(string filePath);
}
