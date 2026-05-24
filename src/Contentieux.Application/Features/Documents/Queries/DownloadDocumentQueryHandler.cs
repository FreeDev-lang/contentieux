using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Documents.Queries;

public class DownloadDocumentQueryHandler : IRequestHandler<DownloadDocumentQuery, (Stream Stream, string FileName, string ContentType)>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IAuditService _auditService;

    public DownloadDocumentQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IFileStorageService fileStorageService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _fileStorageService = fileStorageService;
        _auditService = auditService;
    }

    public async Task<(Stream Stream, string FileName, string ContentType)> Handle(
        DownloadDocumentQuery request,
        CancellationToken cancellationToken)
    {
        var document = await _unitOfWork.Repository<Document>()
            .Query()
            .AsNoTracking()
            .Include(d => d.Case)
            .FirstOrDefaultAsync(d => d.DocumentId == request.DocumentId, cancellationToken);

        if (document is null)
        {
            throw new NotFoundException(nameof(Document), request.DocumentId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, document.Case.DirectionId);

        if (!_fileStorageService.FileExists(document.FilePath))
        {
            throw new NotFoundException("File", document.FileName);
        }

        var stream = await _fileStorageService.GetFileAsync(document.FilePath);

        await _auditService.LogAsync(
            AuditAction.Download,
            nameof(Document),
            document.DocumentId,
            $"Document {document.FileName} downloaded from case {document.Case.ReferenceNumber}.",
            saveImmediately: true);

        return (stream, document.FileName, document.MimeType);
    }
}
