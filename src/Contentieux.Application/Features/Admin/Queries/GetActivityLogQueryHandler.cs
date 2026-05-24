using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Admin.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Admin.Queries;

public class GetActivityLogQueryHandler : IRequestHandler<GetActivityLogQuery, PaginatedResponse<ActivityLogDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetActivityLogQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedResponse<ActivityLogDto>> Handle(GetActivityLogQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<ActivityLog>()
            .Query()
            .AsNoTracking()
            .Include(l => l.User)
            .AsQueryable();

        if (request.UserId.HasValue)
        {
            query = query.Where(l => l.UserId == request.UserId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Action) &&
            Enum.TryParse<AuditAction>(request.Action, true, out var action))
        {
            query = query.Where(l => l.Action == action);
        }

        if (!string.IsNullOrWhiteSpace(request.EntityType))
        {
            query = query.Where(l => l.EntityType == request.EntityType);
        }

        if (request.DateFrom.HasValue)
        {
            query = query.Where(l => l.CreatedAt >= request.DateFrom.Value);
        }

        if (request.DateTo.HasValue)
        {
            query = query.Where(l => l.CreatedAt <= request.DateTo.Value);
        }

        var orderedQuery = query.OrderByDescending(l => l.CreatedAt);

        var paginatedList = await PaginatedList<ActivityLog>.CreateAsync(
            orderedQuery,
            request.Page,
            request.PageSize,
            cancellationToken);

        return new PaginatedResponse<ActivityLogDto>
        {
            Data = paginatedList.Items.Select(AdminMapper.ToActivityLogDto).ToList(),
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
