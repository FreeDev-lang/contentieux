using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Hearings.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Hearings.Queries;

public class GetHearingsByCaseQueryHandler : IRequestHandler<GetHearingsByCaseQuery, List<HearingDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetHearingsByCaseQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<List<HearingDto>> Handle(GetHearingsByCaseQuery request, CancellationToken cancellationToken)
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

        var hearings = await _unitOfWork.Hearings
            .Query()
            .AsNoTracking()
            .Include(h => h.Case)
            .Include(h => h.NextHearing)
            .Include(h => h.CreatedByUser)
            .Where(h => h.CaseId == request.CaseId)
            .OrderByDescending(h => h.HearingDate)
            .ToListAsync(cancellationToken);

        return hearings.Select(HearingMapper.ToDto).ToList();
    }
}
