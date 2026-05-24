using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Hearings.Commands;

public class CreateHearingCommandHandler : IRequestHandler<CreateHearingCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;
    private readonly INotificationService _notificationService;

    public CreateHearingCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService,
        INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
        _notificationService = notificationService;
    }

    public async Task<int> Handle(CreateHearingCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<HearingType>(request.HearingType, true, out var hearingType))
        {
            throw new BadRequestException("Invalid hearing type.");
        }

        var caseEntity = await _unitOfWork.Cases
            .Query()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        var now = DateTime.UtcNow;
        var existingHearingsCount = await _unitOfWork.Hearings
            .Query()
            .CountAsync(h => h.CaseId == request.CaseId, cancellationToken);

        var hearing = new Hearing
        {
            CaseId = request.CaseId,
            HearingDate = request.HearingDate,
            HearingType = hearingType,
            CourtRoom = request.CourtRoom,
            CreatedBy = _currentUserService.UserId,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Hearings.AddAsync(hearing);

        if (existingHearingsCount == 0 && caseEntity.Status == CaseStatus.Ouverte)
        {
            caseEntity.Status = CaseStatus.En_Audience;
            caseEntity.UpdatedAt = now;
            await _unitOfWork.Cases.UpdateAsync(caseEntity);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await HearingReminderScheduler.ScheduleAsync(_notificationService, caseEntity, hearing);

        await _auditService.LogAsync(
            AuditAction.Create,
            nameof(Hearing),
            hearing.HearingId,
            $"Hearing scheduled for case {caseEntity.ReferenceNumber} on {hearing.HearingDate:yyyy-MM-dd}.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return hearing.HearingId;
    }
}
