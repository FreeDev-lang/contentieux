using Contentieux.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Contentieux.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _basePath;

    public FileStorageService(IConfiguration configuration)
    {
        _basePath = configuration["FileStorage:BasePath"] ?? "/var/app/uploads/";
    }

    public async Task<(string storedFileName, string filePath)> SaveFileAsync(Stream fileStream, string originalFileName, string mimeType)
    {
        var extension = Path.GetExtension(originalFileName);
        var storedFileName = $"{Guid.NewGuid()}{extension}";
        var now = DateTime.UtcNow;
        var directory = Path.Combine(_basePath, now.Year.ToString(), now.Month.ToString("D2"));
        Directory.CreateDirectory(directory);

        var filePath = Path.Combine(directory, storedFileName);

        await using var outputStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        await fileStream.CopyToAsync(outputStream);

        return (storedFileName, filePath);
    }

    public Task DeleteFileAsync(string filePath)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }

    public Task<Stream> GetFileAsync(string filePath)
    {
        Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult(stream);
    }

    public bool FileExists(string filePath)
    {
        return File.Exists(filePath);
    }
}
