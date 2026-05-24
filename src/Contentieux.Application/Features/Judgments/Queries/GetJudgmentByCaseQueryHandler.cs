using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Judgments.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Judgments.Queries;

public class GetJudgmentByCaseQueryHandler : IRequestHandler<GetJudgmentByCaseQuery, JudgmentDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetJudgmentByCaseQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<JudgmentDto?> Handle(GetJudgmentByCaseQuery request, CancellationToken cancellationToken)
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

        var judgment = await _unitOfWork.Repository<Judgment>()
            .Query()
            .AsNoTracking()
            .Include(j => j.Case)
            .Include(j => j.CreatedByUser)
            .FirstOrDefaultAsync(j => j.CaseId == request.CaseId, cancellationToken);

        return judgment is null ? null : JudgmentMapper.ToDto(judgment);
    }
}
