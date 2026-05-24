using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Deadlines.Commands;

public class TreatDeadlineCommandHandler : IRequestHandler<TreatDeadlineCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public TreatDeadlineCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(TreatDeadlineCommand request, CancellationToken cancellationToken)
    {
        var deadline = await _unitOfWork.Deadlines
            .Query()
            .Include(d => d.Case)
            .FirstOrDefaultAsync(d => d.DeadlineId == request.DeadlineId, cancellationToken);

        if (deadline is null)
        {
            throw new NotFoundException(nameof(Deadline), request.DeadlineId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, deadline.Case.DirectionId);

        deadline.Status = DeadlineStatus.Traite;
        deadline.TreatedDate = request.TreatedDate;

        await _unitOfWork.Deadlines.UpdateAsync(deadline);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Deadline),
            deadline.DeadlineId,
            $"Deadline {deadline.DeadlineType} marked as treated for case {deadline.Case.ReferenceNumber}.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
