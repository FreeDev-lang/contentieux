using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Judgments.Commands;

public class SetNotificationDateCommandHandler : IRequestHandler<SetNotificationDateCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;
    private readonly IDeadlineCalculatorService _deadlineCalculatorService;

    public SetNotificationDateCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService,
        IDeadlineCalculatorService deadlineCalculatorService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
        _deadlineCalculatorService = deadlineCalculatorService;
    }

    public async Task<Unit> Handle(SetNotificationDateCommand request, CancellationToken cancellationToken)
    {
        var judgment = await _unitOfWork.Repository<Judgment>()
            .Query()
            .Include(j => j.Case)
            .FirstOrDefaultAsync(j => j.JudgmentId == request.JudgmentId, cancellationToken);

        if (judgment is null)
        {
            throw new NotFoundException(nameof(Judgment), request.JudgmentId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, judgment.Case.DirectionId);

        judgment.NotificationDate = request.NotificationDate;
        judgment.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<Judgment>().UpdateAsync(judgment);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Judgment),
            judgment.JudgmentId,
            $"Notification date set to {request.NotificationDate:yyyy-MM-dd} for case {judgment.Case.ReferenceNumber}.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _deadlineCalculatorService.CalculateAndCreateDeadlinesAsync(
            judgment.JudgmentId,
            request.NotificationDate);

        return Unit.Value;
    }
}
