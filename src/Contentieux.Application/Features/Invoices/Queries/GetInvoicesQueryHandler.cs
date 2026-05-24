using Contentieux.Application.Common;
using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Invoices.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Invoices.Queries;

public class GetInvoicesQueryHandler : IRequestHandler<GetInvoicesQuery, PaginatedResponse<InvoiceDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetInvoicesQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<PaginatedResponse<InvoiceDto>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, request.DirectionId);

        var query = _unitOfWork.Repository<Invoice>()
            .Query()
            .AsNoTracking()
            .Include(i => i.Case)
            .Include(i => i.Intermediary)
            .Include(i => i.ValidatedByUser)
            .Include(i => i.CreatedByUser)
            .AsQueryable();

        if (directionId.HasValue)
        {
            query = query.Where(i => i.Case.DirectionId == directionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<InvoiceStatus>(request.Status, true, out var status))
        {
            query = query.Where(i => i.Status == status);
        }

        if (request.IntermediaryId.HasValue)
        {
            query = query.Where(i => i.IntermediaryId == request.IntermediaryId.Value);
        }

        if (request.DateFrom.HasValue)
        {
            query = query.Where(i => i.InvoiceDate >= request.DateFrom.Value);
        }

        if (request.DateTo.HasValue)
        {
            query = query.Where(i => i.InvoiceDate <= request.DateTo.Value);
        }

        var orderedQuery = query.OrderByDescending(i => i.InvoiceDate);

        var paginatedList = await PaginatedList<Invoice>.CreateAsync(
            orderedQuery,
            request.Page,
            request.PageSize,
            cancellationToken);

        return new PaginatedResponse<InvoiceDto>
        {
            Data = paginatedList.Items.Select(InvoiceMapper.ToDto).ToList(),
            Pagination = new Pagination
            {
                Page = paginatedList.Page,
                PageSize = paginatedList.PageSize,
                TotalItems = paginatedList.TotalItems,
                TotalPages = paginatedList.TotalPages
            }
        };
    }
}
