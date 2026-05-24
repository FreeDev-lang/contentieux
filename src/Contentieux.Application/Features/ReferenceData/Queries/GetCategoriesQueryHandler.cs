using Contentieux.Application.Features.ReferenceData.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.ReferenceData.Queries;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<CategoryLookupDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoriesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CategoryLookupDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<CaseCategory>()
            .Query()
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.CategoryName)
            .Select(c => new CategoryLookupDto
            {
                Id = c.CategoryId,
                Name = c.CategoryName,
                ParentId = c.ParentCategoryId
            })
            .ToListAsync(cancellationToken);
    }
}
