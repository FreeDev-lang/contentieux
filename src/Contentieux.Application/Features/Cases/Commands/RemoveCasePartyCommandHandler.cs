using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases.Commands;

public class RemoveCasePartyCommandHandler : IRequestHandler<RemoveCasePartyCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public RemoveCasePartyCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(RemoveCasePartyCommand request, CancellationToken cancellationToken)
    {
        var caseParty = await _unitOfWork.Repository<CaseParty>()
            .Query()
            .Include(cp => cp.Case)
            .Include(cp => cp.Party)
            .FirstOrDefaultAsync(cp => cp.CasePartyId == request.CasePartyId, cancellationToken);

        if (caseParty is null)
        {
            throw new NotFoundException(nameof(CaseParty), request.CasePartyId);
        }

        if (caseParty.CaseId != request.CaseId)
        {
            throw new BadRequestException("Case party does not belong to this case.");
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseParty.Case.DirectionId);

        var caseParties = await _unitOfWork.Repository<CaseParty>()
            .Query()
            .Where(cp => cp.CaseId == request.CaseId)
            .ToListAsync(cancellationToken);

        var remainingDemandeurs = caseParties.Count(cp =>
            cp.CasePartyId != request.CasePartyId && cp.RoleInCase == RoleInCase.Demandeur);

        var remainingDefendeurs = caseParties.Count(cp =>
            cp.CasePartyId != request.CasePartyId && cp.RoleInCase == RoleInCase.Defendeur);

        if (remainingDemandeurs < 1 || remainingDefendeurs < 1)
        {
            throw new BadRequestException("Cannot remove: case must have at least one demandeur and one defendeur (RG-01)");
        }

        await _unitOfWork.Repository<CaseParty>().DeleteAsync(caseParty);

        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Case),
            caseParty.CaseId,
            $"Party {caseParty.Party.FullName} removed from case {caseParty.Case.ReferenceNumber}.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
