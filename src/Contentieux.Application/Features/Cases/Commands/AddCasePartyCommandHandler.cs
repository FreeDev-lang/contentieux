using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases.Commands;

public class AddCasePartyCommandHandler : IRequestHandler<AddCasePartyCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public AddCasePartyCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<int> Handle(AddCasePartyCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<RoleInCase>(request.RoleInCase, true, out var roleInCase))
        {
            throw new BadRequestException("Invalid role in case.");
        }

        var caseEntity = await _unitOfWork.Cases
            .Query()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        var party = await _unitOfWork.Repository<Party>().GetByIdAsync(request.PartyId);

        if (party is null)
        {
            throw new NotFoundException(nameof(Party), request.PartyId);
        }

        var alreadyLinked = await _unitOfWork.Repository<CaseParty>()
            .Query()
            .AnyAsync(
                cp => cp.CaseId == request.CaseId
                    && cp.PartyId == request.PartyId
                    && cp.RoleInCase == roleInCase,
                cancellationToken);

        if (alreadyLinked)
        {
            throw new BadRequestException("This party is already associated with the case in this role.");
        }

        var now = DateTime.UtcNow;

        var caseParty = new CaseParty
        {
            CaseId = request.CaseId,
            PartyId = request.PartyId,
            RoleInCase = roleInCase,
            Notes = request.Notes,
            CreatedAt = now
        };

        await _unitOfWork.Repository<CaseParty>().AddAsync(caseParty);

        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Case),
            caseEntity.CaseId,
            $"Party {party.FullName} added to case {caseEntity.ReferenceNumber} as {roleInCase}.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return caseParty.CasePartyId;
    }
}
