using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.LegalServings.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.LegalServings.Queries;

public class GetServingsByCaseQueryHandler : IRequestHandler<GetServingsByCaseQuery, List<LegalServingDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetServingsByCaseQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<List<LegalServingDto>> Handle(GetServingsByCaseQuery request, CancellationToken cancellationToken)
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

        var servings = await _unitOfWork.Repository<LegalServing>()
            .Query()
            .AsNoTracking()
            .Include(s => s.Case)
            .Include(s => s.Intermediary)
            .Include(s => s.CreatedByUser)
            .Where(s => s.CaseId == request.CaseId)
            .OrderByDescending(s => s.ServingDate)
            .ToListAsync(cancellationToken);

        return servings.Select(LegalServingMapper.ToDto).ToList();
    }
}
