using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Invoices.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Invoices.Queries;

public class GetInvoicesByCaseQueryHandler : IRequestHandler<GetInvoicesByCaseQuery, List<InvoiceDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetInvoicesByCaseQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<List<InvoiceDto>> Handle(GetInvoicesByCaseQuery request, CancellationToken cancellationToken)
    {
        var caseEntity = await _unitOfWork.Cases
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        var invoices = await _unitOfWork.Repository<Invoice>()
            .Query()
            .AsNoTracking()
            .Include(i => i.Case)
            .Include(i => i.Intermediary)
            .Include(i => i.ValidatedByUser)
            .Include(i => i.CreatedByUser)
            .Where(i => i.CaseId == request.CaseId)
            .OrderByDescending(i => i.InvoiceDate)
            .ToListAsync(cancellationToken);

        return invoices.Select(InvoiceMapper.ToDto).ToList();
    }
}
