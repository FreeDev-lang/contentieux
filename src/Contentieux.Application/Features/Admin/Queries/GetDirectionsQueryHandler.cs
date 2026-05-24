using Contentieux.Application.Features.Admin.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Admin.Queries;

public class GetDirectionsQueryHandler : IRequestHandler<GetDirectionsQuery, List<DirectionDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDirectionsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<DirectionDto>> Handle(GetDirectionsQuery request, CancellationToken cancellationToken)
    {
        var directions = await _unitOfWork.Repository<Direction>()
            .Query()
            .AsNoTracking()
            .OrderBy(d => d.DirectionName)
            .ToListAsync(cancellationToken);

        var directionIds = directions.Select(d => d.DirectionId).ToList();

        var userCounts = await _unitOfWork.Repository<User>()
            .Query()
            .AsNoTracking()
            .Where(u => directionIds.Contains(u.DirectionId))
            .GroupBy(u => u.DirectionId)
            .Select(g => new { DirectionId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.DirectionId, x => x.Count, cancellationToken);

        var caseCounts = await _unitOfWork.Cases
            .Query()
            .AsNoTracking()
            .Where(c => directionIds.Contains(c.DirectionId))
            .GroupBy(c => c.DirectionId)
            .Select(g => new { DirectionId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.DirectionId, x => x.Count, cancellationToken);

        return directions
            .Select(d => AdminMapper.ToDirectionDto(
                d,
                userCounts.GetValueOrDefault(d.DirectionId),
                caseCounts.GetValueOrDefault(d.DirectionId)))
            .ToList();
    }
}
