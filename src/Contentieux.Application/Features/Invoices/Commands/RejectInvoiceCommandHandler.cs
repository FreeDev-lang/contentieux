using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Invoices.Commands;

public class RejectInvoiceCommandHandler : IRequestHandler<RejectInvoiceCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly INotificationService _notificationService;
    private readonly IAuditService _auditService;

    public RejectInvoiceCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        INotificationService notificationService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _notificationService = notificationService;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(RejectInvoiceCommand request, CancellationToken cancellationToken)
    {
        InvoiceAccess.EnsureManagerRole(_currentUserService);

        var invoice = await _unitOfWork.Repository<Invoice>()
            .Query()
            .Include(i => i.Case)
            .FirstOrDefaultAsync(i => i.InvoiceId == request.InvoiceId, cancellationToken);

        if (invoice is null)
        {
            throw new NotFoundException(nameof(Invoice), request.InvoiceId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, invoice.Case.DirectionId);

        if (invoice.Status != InvoiceStatus.Soumise)
        {
            throw new BadRequestException("Only submitted invoices can be rejected.");
        }

        invoice.Status = InvoiceStatus.Rejetee;
        invoice.RejectionReason = request.RejectionReason;
        invoice.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<Invoice>().UpdateAsync(invoice);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Invoice),
            invoice.InvoiceId,
            $"Invoice {invoice.InvoiceNumber} rejected.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notificationService.CreateAsync(
            invoice.CreatedBy,
            invoice.CaseId,
            NotificationType.InvoiceToValidate,
            "Facture rejetee",
            $"La facture {invoice.InvoiceNumber} a ete rejetee: {request.RejectionReason}",
            NotificationSeverity.Warning,
            $"/invoices/{invoice.InvoiceId}");

        return Unit.Value;
    }
}
