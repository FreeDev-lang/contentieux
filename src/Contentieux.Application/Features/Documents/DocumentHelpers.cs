using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Documents.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Documents;

internal static class DocumentMapper
{
    public static DocumentDto ToDto(Document document)
    {
        return new DocumentDto
        {
            DocumentId = document.DocumentId,
            CaseId = document.CaseId,
            FileName = document.FileName,
            StoredFileName = document.StoredFileName,
            FileSize = document.FileSize,
            MimeType = document.MimeType,
            DocumentType = document.DocumentType.ToString(),
            Description = document.Description,
            UploadedByName = document.UploadedByUser.FullName,
            UploadedAt = document.UploadedAt
        };
    }
}

internal static class DocumentAccess
{
    private const long MaxFileSizeBytes = 20 * 1024 * 1024;

    private static readonly HashSet<string> AllowedMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "application/pdf",
        "image/jpeg",
        "image/png"
    };

    public static void ValidateFileSize(long fileSize)
    {
        if (fileSize > MaxFileSizeBytes)
        {
            throw new BadRequestException("File size must not exceed 20 MB.");
        }
    }

    public static void ValidateMimeType(string mimeType)
    {
        if (!AllowedMimeTypes.Contains(mimeType))
        {
            throw new BadRequestException("Only PDF, JPG, and PNG files are allowed.");
        }
    }

    public static async Task EnsureHasDeletePermissionAsync(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        CancellationToken cancellationToken)
    {
        var hasPermission = await unitOfWork.Repository<User>()
            .Query()
            .AsNoTracking()
            .Where(u => u.UserId == currentUserService.UserId)
            .SelectMany(u => u.Role.RolePermissions)
            .AnyAsync(rp => rp.Permission.PermissionCode == "documents.delete", cancellationToken);

        if (!hasPermission)
        {
            throw new ForbiddenException("You do not have permission to delete documents.");
        }
    }
}
