using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases.Commands;

public class ChangeCaseStatusCommandHandler : IRequestHandler<ChangeCaseStatusCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public ChangeCaseStatusCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(ChangeCaseStatusCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<CaseStatus>(request.NewStatus, true, out var newStatus))
        {
            throw new BadRequestException("Invalid case status.");
        }

        var caseEntity = await _unitOfWork.Cases
            .Query()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        if (!CaseStatusTransitions.IsTransitionAllowed(caseEntity.Status, newStatus))
        {
            throw new BadRequestException($"Transition from {caseEntity.Status} to {newStatus} is not allowed.");
        }

        var oldStatus = caseEntity.Status;
        var now = DateTime.UtcNow;

        caseEntity.Status = newStatus;
        caseEntity.UpdatedAt = now;

        if (newStatus == CaseStatus.Cloturee)
        {
            caseEntity.ClosedAt = now;
        }

        if (newStatus == CaseStatus.Archivee)
        {
            caseEntity.ArchivedAt = now;
        }

        await _unitOfWork.Cases.UpdateAsync(caseEntity);
        await _auditService.LogAsync(
            AuditAction.StatusChange,
            nameof(Case),
            caseEntity.CaseId,
            request.Reason ?? $"Status changed from {oldStatus} to {newStatus}.",
            new { Status = oldStatus.ToString() },
            new { Status = newStatus.ToString() });
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
