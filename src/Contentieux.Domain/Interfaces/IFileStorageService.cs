namespace Contentieux.Domain.Interfaces;

public interface IFileStorageService
{
    Task<(string storedFileName, string filePath)> SaveFileAsync(Stream fileStream, string originalFileName, string mimeType);
    Task DeleteFileAsync(string filePath);
    Task<Stream> GetFileAsync(string filePath);
    bool FileExists(string filePath);
}
