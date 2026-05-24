using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Invoices.Commands;

public class ValidateInvoiceCommandHandler : IRequestHandler<ValidateInvoiceCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public ValidateInvoiceCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(ValidateInvoiceCommand request, CancellationToken cancellationToken)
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
            throw new BadRequestException("Only submitted invoices can be validated.");
        }

        var now = DateTime.UtcNow;

        invoice.Status = InvoiceStatus.Validee;
        invoice.ValidatedBy = _currentUserService.UserId;
        invoice.ValidatedAt = now;
        invoice.UpdatedAt = now;

        await _unitOfWork.Repository<Invoice>().UpdateAsync(invoice);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Invoice),
            invoice.InvoiceId,
            $"Invoice {invoice.InvoiceNumber} validated.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
