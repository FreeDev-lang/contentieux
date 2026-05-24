using Contentieux.Application.Common;
using Contentieux.Application.Features.Invoices.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Invoices.Queries;

public class GetInvoiceSummaryQueryHandler : IRequestHandler<GetInvoiceSummaryQuery, InvoiceSummaryDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetInvoiceSummaryQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<InvoiceSummaryDto> Handle(GetInvoiceSummaryQuery request, CancellationToken cancellationToken)
    {
        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, request.DirectionId);

        var query = _unitOfWork.Repository<Invoice>()
            .Query()
            .AsNoTracking()
            .Include(i => i.Case)
            .Where(i => i.Status != InvoiceStatus.Rejetee);

        if (directionId.HasValue)
        {
            query = query.Where(i => i.Case.DirectionId == directionId.Value);
        }

        if (request.DateFrom.HasValue)
        {
            query = query.Where(i => i.InvoiceDate >= request.DateFrom.Value);
        }

        if (request.DateTo.HasValue)
        {
            query = query.Where(i => i.InvoiceDate <= request.DateTo.Value);
        }

        var invoices = await query.ToListAsync(cancellationToken);

        var pending = invoices.Where(i => i.Status is InvoiceStatus.Soumise or InvoiceStatus.Validee).ToList();
        var paid = invoices.Where(i => i.Status == InvoiceStatus.Payee).ToList();

        return new InvoiceSummaryDto
        {
            TotalCount = invoices.Count,
            TotalAmountTtc = invoices.Sum(i => i.AmountTtc),
            PendingCount = pending.Count,
            PendingAmount = pending.Sum(i => i.AmountTtc),
            PaidCount = paid.Count,
            PaidAmount = paid.Sum(i => i.AmountTtc)
        };
    }
}
