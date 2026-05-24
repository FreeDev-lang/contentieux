using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Judgments.Commands;

public class CreateJudgmentCommandHandler : IRequestHandler<CreateJudgmentCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public CreateJudgmentCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreateJudgmentCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<JudgmentResult>(request.Result, true, out var result))
        {
            throw new BadRequestException("Invalid judgment result.");
        }

        if (!Enum.TryParse<FinancialImpactType>(request.FinancialImpactType, true, out var financialImpactType))
        {
            throw new BadRequestException("Invalid financial impact type.");
        }

        var caseEntity = await _unitOfWork.Cases
            .Query()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        var existingJudgment = await _unitOfWork.Repository<Judgment>()
            .Query()
            .AnyAsync(j => j.CaseId == request.CaseId, cancellationToken);

        if (existingJudgment)
        {
            throw new BadRequestException("A judgment already exists for this case.");
        }

        var now = DateTime.UtcNow;

        var judgment = new Judgment
        {
            CaseId = request.CaseId,
            JudgmentDate = request.JudgmentDate,
            JudgmentNumber = request.JudgmentNumber,
            DecisionSummary = request.DecisionSummary,
            Result = result,
            FinancialImpactType = financialImpactType,
            Amount = request.Amount,
            IsContradictory = request.IsContradictory,
            IsExecutable = request.IsExecutable,
            CreatedBy = _currentUserService.UserId,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Repository<Judgment>().AddAsync(judgment);

        caseEntity.Status = CaseStatus.Jugee;
        caseEntity.UpdatedAt = now;
        await _unitOfWork.Cases.UpdateAsync(caseEntity);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Create,
            nameof(Judgment),
            judgment.JudgmentId,
            $"Judgment created for case {caseEntity.ReferenceNumber}.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return judgment.JudgmentId;
    }
}
