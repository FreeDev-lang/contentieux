namespace Contentieux.Application.Common.Helpers;

public static class FileValidationHelper
{
    private static readonly Dictionary<string, byte[][]> FileSignatures = new()
    {
        { "application/pdf", new[] { new byte[] { 0x25, 0x50, 0x44, 0x46 } } },
        { "image/jpeg", new[] { new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, new byte[] { 0xFF, 0xD8, 0xFF, 0xE1 }, new byte[] { 0xFF, 0xD8, 0xFF, 0xE8 }, new byte[] { 0xFF, 0xD8, 0xFF, 0xDB } } },
        { "image/png", new[] { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } } }
    };

    private static readonly HashSet<string> AllowedMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "application/pdf",
        "image/jpeg",
        "image/png"
    };

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf",
        ".jpg",
        ".jpeg",
        ".png"
    };

    private const long MaxFileSizeBytes = 20 * 1024 * 1024;

    public static (bool isValid, string? error) ValidateFile(Stream fileStream, string fileName, string contentType, long fileSize)
    {
        if (fileSize <= 0)
            return (false, "File is empty.");

        if (fileSize > MaxFileSizeBytes)
            return (false, "File exceeds maximum size of 20MB.");

        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            return (false, $"File extension '{extension}' is not allowed. Allowed: .pdf, .jpg, .jpeg, .png");

        if (!AllowedMimeTypes.Contains(contentType))
            return (false, $"MIME type '{contentType}' is not allowed. Allowed: application/pdf, image/jpeg, image/png");

        if (!ValidateMagicBytes(fileStream, contentType))
            return (false, "File content does not match declared type. Possible tampered file.");

        return (true, null);
    }

    private static bool ValidateMagicBytes(Stream stream, string mimeType)
    {
        if (!FileSignatures.TryGetValue(mimeType, out var signatures))
            return false;

        var originalPosition = stream.Position;
        stream.Position = 0;

        var headerBytes = new byte[8];
        var bytesRead = stream.Read(headerBytes, 0, headerBytes.Length);

        stream.Position = originalPosition;

        if (bytesRead < 4)
            return false;

        foreach (var signature in signatures)
        {
            if (headerBytes.Take(signature.Length).SequenceEqual(signature))
                return true;
        }

        return false;
    }
}
