using Contentieux.Application.Common;
using Contentieux.Application.Features.Hearings.Dtos;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Hearings.Queries;

public class GetCalendarQueryHandler : IRequestHandler<GetCalendarQuery, List<CalendarEventDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetCalendarQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<List<CalendarEventDto>> Handle(GetCalendarQuery request, CancellationToken cancellationToken)
    {
        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, null);

        // Query params bind from the URL as Kind=Unspecified, which Npgsql
        // refuses to compare against a timestamptz column. Treat the supplied
        // calendar bounds as UTC.
        var from = DateTime.SpecifyKind(request.From, DateTimeKind.Utc);
        var to = DateTime.SpecifyKind(request.To, DateTimeKind.Utc);

        var query = _unitOfWork.Hearings
            .Query()
            .AsNoTracking()
            .Include(h => h.Case)
                .ThenInclude(c => c.Court)
            .Where(h => h.HearingDate >= from && h.HearingDate <= to);

        if (directionId.HasValue)
        {
            query = query.Where(h => h.Case.DirectionId == directionId.Value);
        }

        var hearings = await query
            .OrderBy(h => h.HearingDate)
            .ToListAsync(cancellationToken);

        return hearings.Select(HearingMapper.ToCalendarEventDto).ToList();
    }
}
