using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Correspondences.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Correspondences.Queries;

public class GetCorrespondencesByCaseQueryHandler : IRequestHandler<GetCorrespondencesByCaseQuery, List<CorrespondenceDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetCorrespondencesByCaseQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<List<CorrespondenceDto>> Handle(GetCorrespondencesByCaseQuery request, CancellationToken cancellationToken)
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

        var correspondences = await _unitOfWork.Repository<Correspondence>()
            .Query()
            .AsNoTracking()
            .Include(c => c.CreatedByUser)
            .Where(c => c.CaseId == request.CaseId)
            .OrderByDescending(c => c.CorrespondenceDate)
            .ToListAsync(cancellationToken);

        return correspondences.Select(CorrespondenceMapper.ToDto).ToList();
    }
}
