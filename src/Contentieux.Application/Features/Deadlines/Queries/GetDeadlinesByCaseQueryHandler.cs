using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Deadlines.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Deadlines.Queries;

public class GetDeadlinesByCaseQueryHandler : IRequestHandler<GetDeadlinesByCaseQuery, List<DeadlineDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetDeadlinesByCaseQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<List<DeadlineDto>> Handle(GetDeadlinesByCaseQuery request, CancellationToken cancellationToken)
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

        var today = DateTime.UtcNow.Date;

        var deadlines = await _unitOfWork.Deadlines
            .Query()
            .AsNoTracking()
            .Include(d => d.Case)
            .Where(d => d.CaseId == request.CaseId)
            .OrderBy(d => d.EndDate)
            .ToListAsync(cancellationToken);

        return deadlines.Select(d => DeadlineMapper.ToDto(d, today)).ToList();
    }
}
