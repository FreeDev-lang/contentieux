using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Cases.Dtos;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases.Queries;

public class GetCasesQueryHandler : IRequestHandler<GetCasesQuery, PaginatedResponse<CaseListDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetCasesQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<PaginatedResponse<CaseListDto>> Handle(GetCasesQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Cases.Query()
            .Include(c => c.Category)
            .Include(c => c.Court)
            .Include(c => c.Direction)
            .Include(c => c.CaseParties)
                .ThenInclude(cp => cp.Party)
            .Include(c => c.CaseIntermediaries)
            .AsQueryable();

        query = CaseQueryBuilder.ApplyFilters(query, request, _currentUserService);

        var projectedQuery = CaseQueryBuilder.ProjectToListDto(query)
            .OrderByDescending(c => c.CreatedAt);

        var paginatedList = await PaginatedList<CaseListDto>.CreateAsync(
            projectedQuery,
            request.Page,
            request.PageSize,
            cancellationToken);

        return new PaginatedResponse<CaseListDto>
        {
            Data = paginatedList.Items,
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
