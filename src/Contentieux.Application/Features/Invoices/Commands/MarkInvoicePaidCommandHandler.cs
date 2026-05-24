using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Invoices.Commands;

public class MarkInvoicePaidCommandHandler : IRequestHandler<MarkInvoicePaidCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public MarkInvoicePaidCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(MarkInvoicePaidCommand request, CancellationToken cancellationToken)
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

        if (invoice.Status != InvoiceStatus.Validee)
        {
            throw new BadRequestException("Only validated invoices can be marked as paid.");
        }

        invoice.Status = InvoiceStatus.Payee;
        invoice.PaidAt = request.PaidAt;
        invoice.PaymentReference = request.PaymentReference;
        invoice.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<Invoice>().UpdateAsync(invoice);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Invoice),
            invoice.InvoiceId,
            $"Invoice {invoice.InvoiceNumber} marked as paid.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
