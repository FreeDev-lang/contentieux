using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Common.Helpers;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Documents.Commands;

public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IAuditService _auditService;

    public UploadDocumentCommandHandler(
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

    public async Task<int> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        var (isValid, error) = FileValidationHelper.ValidateFile(request.FileStream, request.FileName, request.ContentType, request.FileSize);
        if (!isValid)
            throw new BadRequestException(error!);

        if (!Enum.TryParse<DocumentType>(request.DocumentType, true, out var documentType))
        {
            throw new BadRequestException("Invalid document type.");
        }

        var caseEntity = await _unitOfWork.Cases
            .Query()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        var (storedFileName, filePath) = await _fileStorageService.SaveFileAsync(
            request.FileStream,
            request.FileName,
            request.ContentType);

        var now = DateTime.UtcNow;

        var document = new Document
        {
            CaseId = request.CaseId,
            FileName = request.FileName,
            StoredFileName = storedFileName,
            FilePath = filePath,
            FileSize = request.FileSize,
            MimeType = request.ContentType,
            DocumentType = documentType,
            Description = request.Description,
            UploadedBy = _currentUserService.UserId,
            UploadedAt = now
        };

        await _unitOfWork.Repository<Document>().AddAsync(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Create,
            nameof(Document),
            document.DocumentId,
            $"Document {document.FileName} uploaded for case {caseEntity.ReferenceNumber}.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return document.DocumentId;
    }
}
