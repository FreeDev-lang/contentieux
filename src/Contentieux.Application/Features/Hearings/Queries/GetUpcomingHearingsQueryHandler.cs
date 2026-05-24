using Contentieux.Application.Common;
using Contentieux.Application.Features.Hearings.Dtos;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Hearings.Queries;

public class GetUpcomingHearingsQueryHandler : IRequestHandler<GetUpcomingHearingsQuery, List<HearingDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetUpcomingHearingsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<List<HearingDto>> Handle(GetUpcomingHearingsQuery request, CancellationToken cancellationToken)
    {
        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, null);
        var from = DateTime.UtcNow;
        var to = from.AddDays(7);

        var query = _unitOfWork.Hearings
            .Query()
            .AsNoTracking()
            .Include(h => h.Case)
            .Include(h => h.NextHearing)
            .Include(h => h.CreatedByUser)
            .Where(h => h.HearingDate >= from && h.HearingDate <= to);

        if (directionId.HasValue)
        {
            query = query.Where(h => h.Case.DirectionId == directionId.Value);
        }

        var hearings = await query
            .OrderBy(h => h.HearingDate)
            .ToListAsync(cancellationToken);

        return hearings.Select(HearingMapper.ToDto).ToList();
    }
}
