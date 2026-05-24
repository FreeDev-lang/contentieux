using Contentieux.Application.Features.ReferenceData.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.ReferenceData.Queries;

public class GetDirectionsLookupQueryHandler : IRequestHandler<GetDirectionsLookupQuery, List<DirectionLookupDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDirectionsLookupQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<DirectionLookupDto>> Handle(GetDirectionsLookupQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<Direction>()
            .Query()
            .AsNoTracking()
            .Where(d => d.IsActive)
            .OrderBy(d => d.DirectionName)
            .Select(d => new DirectionLookupDto
            {
                Id = d.DirectionId,
                Name = d.DirectionName,
                Code = d.DirectionCode,
                Wilaya = d.Wilaya
            })
            .ToListAsync(cancellationToken);
    }
}
