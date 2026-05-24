using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Documents;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Invoices.Commands;

public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFileStorageService _fileStorageService;
    private readonly INotificationService _notificationService;
    private readonly IAuditService _auditService;

    public CreateInvoiceCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IFileStorageService fileStorageService,
        INotificationService notificationService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _fileStorageService = fileStorageService;
        _notificationService = notificationService;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<InvoiceType>(request.InvoiceType, true, out var invoiceType))
        {
            throw new BadRequestException("Invalid invoice type.");
        }

        var caseEntity = await _unitOfWork.Cases
            .Query()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        var intermediary = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .FirstOrDefaultAsync(i => i.IntermediaryId == request.IntermediaryId && i.IsActive, cancellationToken);

        if (intermediary is null)
        {
            throw new NotFoundException(nameof(Intermediary), request.IntermediaryId);
        }

        var now = DateTime.UtcNow;
        int? documentId = null;

        if (request.FileStream is not null && request.FileSize.HasValue && !string.IsNullOrWhiteSpace(request.FileName) && !string.IsNullOrWhiteSpace(request.ContentType))
        {
            DocumentAccess.ValidateFileSize(request.FileSize.Value);
            DocumentAccess.ValidateMimeType(request.ContentType);

            var (storedFileName, filePath) = await _fileStorageService.SaveFileAsync(
                request.FileStream,
                request.FileName,
                request.ContentType);

            var document = new Document
            {
                CaseId = request.CaseId,
                FileName = request.FileName,
                StoredFileName = storedFileName,
                FilePath = filePath,
                FileSize = request.FileSize.Value,
                MimeType = request.ContentType,
                DocumentType = DocumentType.Facture,
                Description = $"Scan facture {request.InvoiceNumber}",
                UploadedBy = _currentUserService.UserId,
                UploadedAt = now
            };

            await _unitOfWork.Repository<Document>().AddAsync(document);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            documentId = document.DocumentId;
        }

        var invoice = new Invoice
        {
            InvoiceNumber = request.InvoiceNumber,
            CaseId = request.CaseId,
            IntermediaryId = request.IntermediaryId,
            InvoiceDate = request.InvoiceDate,
            AmountHt = request.AmountHt,
            TaxAmount = request.TaxAmount,
            AmountTtc = request.AmountTtc,
            InvoiceType = invoiceType,
            Description = request.Description,
            Status = InvoiceStatus.Soumise,
            DocumentId = documentId,
            CreatedBy = _currentUserService.UserId,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Repository<Invoice>().AddAsync(invoice);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notificationService.NotifyRoleAsync(
            "responsable",
            caseEntity.DirectionId,
            caseEntity.CaseId,
            NotificationType.InvoiceToValidate,
            "Facture a valider",
            $"La facture {invoice.InvoiceNumber} ({invoice.AmountTtc:N2} DZD) necessite validation.",
            NotificationSeverity.Info,
            $"/invoices/{invoice.InvoiceId}");

        await _auditService.LogAsync(
            AuditAction.Create,
            nameof(Invoice),
            invoice.InvoiceId,
            $"Invoice {invoice.InvoiceNumber} created for case {caseEntity.ReferenceNumber}.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return invoice.InvoiceId;
    }
}
