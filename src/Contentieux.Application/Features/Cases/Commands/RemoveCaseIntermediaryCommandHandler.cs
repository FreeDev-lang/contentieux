using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases.Commands;

public class RemoveCaseIntermediaryCommandHandler : IRequestHandler<RemoveCaseIntermediaryCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public RemoveCaseIntermediaryCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(RemoveCaseIntermediaryCommand request, CancellationToken cancellationToken)
    {
        var caseIntermediary = await _unitOfWork.Repository<CaseIntermediary>()
            .Query()
            .Include(ci => ci.Case)
            .Include(ci => ci.Intermediary)
            .FirstOrDefaultAsync(ci => ci.CaseIntermediaryId == request.CaseIntermediaryId, cancellationToken);

        if (caseIntermediary is null)
        {
            throw new NotFoundException(nameof(CaseIntermediary), request.CaseIntermediaryId);
        }

        if (caseIntermediary.CaseId != request.CaseId)
        {
            throw new BadRequestException("Case intermediary does not belong to this case.");
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseIntermediary.Case.DirectionId);

        var caseIntermediaries = await _unitOfWork.Repository<CaseIntermediary>()
            .Query()
            .Where(ci => ci.CaseId == request.CaseId)
            .ToListAsync(cancellationToken);

        var hasRemainingLawyer = caseIntermediaries.Any(ci =>
            ci.CaseIntermediaryId != request.CaseIntermediaryId
            && ci.RoleInCase is IntermediaryRole.AvocatPrincipal or IntermediaryRole.AvocatAdverse);

        if (!hasRemainingLawyer)
        {
            throw new BadRequestException("Cannot remove: case must be linked to at least one avocat (RG-02)");
        }

        await _unitOfWork.Repository<CaseIntermediary>().DeleteAsync(caseIntermediary);

        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Case),
            caseIntermediary.CaseId,
            $"Intermediary {caseIntermediary.Intermediary.FullName} removed from case {caseIntermediary.Case.ReferenceNumber}.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
