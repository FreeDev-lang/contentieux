using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases.Commands;

public class AddCaseIntermediaryCommandHandler : IRequestHandler<AddCaseIntermediaryCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public AddCaseIntermediaryCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<int> Handle(AddCaseIntermediaryCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<IntermediaryRole>(request.RoleInCase, true, out var roleInCase))
        {
            throw new BadRequestException("Invalid intermediary role.");
        }

        var caseEntity = await _unitOfWork.Cases
            .Query()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        var intermediary = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .FirstOrDefaultAsync(i => i.IntermediaryId == request.IntermediaryId && i.IsActive, cancellationToken);

        if (intermediary is null)
        {
            throw new NotFoundException(nameof(Intermediary), request.IntermediaryId);
        }

        var now = DateTime.UtcNow;

        var caseIntermediary = new CaseIntermediary
        {
            CaseId = request.CaseId,
            IntermediaryId = request.IntermediaryId,
            RoleInCase = roleInCase,
            AssignedDate = now,
            Notes = request.Notes,
            CreatedAt = now
        };

        await _unitOfWork.Repository<CaseIntermediary>().AddAsync(caseIntermediary);

        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Case),
            caseEntity.CaseId,
            $"Intermediary {intermediary.FullName} added to case {caseEntity.ReferenceNumber} as {roleInCase}.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return caseIntermediary.CaseIntermediaryId;
    }
}
