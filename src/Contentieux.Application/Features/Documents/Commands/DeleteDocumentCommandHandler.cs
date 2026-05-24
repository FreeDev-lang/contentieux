using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Documents.Commands;

public class DeleteDocumentCommandHandler : IRequestHandler<DeleteDocumentCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IAuditService _auditService;

    public DeleteDocumentCommandHandler(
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

    public async Task<Unit> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        await DocumentAccess.EnsureHasDeletePermissionAsync(_unitOfWork, _currentUserService, cancellationToken);

        var document = await _unitOfWork.Repository<Document>()
            .Query()
            .Include(d => d.Case)
            .FirstOrDefaultAsync(d => d.DocumentId == request.DocumentId, cancellationToken);

        if (document is null)
        {
            throw new NotFoundException(nameof(Document), request.DocumentId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, document.Case.DirectionId);

        await _fileStorageService.DeleteFileAsync(document.FilePath);
        await _unitOfWork.Repository<Document>().DeleteAsync(document);
        await _auditService.LogAsync(
            AuditAction.Delete,
            nameof(Document),
            request.DocumentId,
            $"Document {document.FileName} deleted from case {document.Case.ReferenceNumber}.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
