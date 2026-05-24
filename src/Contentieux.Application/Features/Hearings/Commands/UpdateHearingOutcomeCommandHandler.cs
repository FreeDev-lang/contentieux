using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Hearings.Commands;

public class UpdateHearingOutcomeCommandHandler : IRequestHandler<UpdateHearingOutcomeCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;
    private readonly INotificationService _notificationService;

    public UpdateHearingOutcomeCommandHandler(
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

    public async Task<Unit> Handle(UpdateHearingOutcomeCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<HearingOutcome>(request.Outcome, true, out var outcome))
        {
            throw new BadRequestException("Invalid hearing outcome.");
        }

        var hearing = await _unitOfWork.Hearings
            .Query()
            .Include(h => h.Case)
            .FirstOrDefaultAsync(h => h.HearingId == request.HearingId, cancellationToken);

        if (hearing is null)
        {
            throw new NotFoundException(nameof(Hearing), request.HearingId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, hearing.Case.DirectionId);

        if (outcome == HearingOutcome.Renvoi)
        {
            if (!request.NextHearingDate.HasValue)
            {
                throw new BadRequestException("Next hearing date is required for renvoi outcome.");
            }

            if (request.NextHearingDate.Value <= hearing.HearingDate)
            {
                throw new BadRequestException("Next hearing date must be after the current hearing date.");
            }
        }

        var now = DateTime.UtcNow;
        var caseEntity = hearing.Case;

        hearing.Outcome = outcome;
        hearing.OutcomeNotes = request.OutcomeNotes;
        hearing.UpdatedAt = now;

        switch (outcome)
        {
            case HearingOutcome.Renvoi:
                var nextHearing = new Hearing
                {
                    CaseId = hearing.CaseId,
                    HearingDate = request.NextHearingDate!.Value,
                    HearingType = HearingType.Renvoi,
                    CourtRoom = hearing.CourtRoom,
                    CreatedBy = _currentUserService.UserId,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                await _unitOfWork.Hearings.AddAsync(nextHearing);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                hearing.NextHearingId = nextHearing.HearingId;
                caseEntity.Status = CaseStatus.En_Audience;
                caseEntity.UpdatedAt = now;

                await HearingReminderScheduler.ScheduleAsync(_notificationService, caseEntity, nextHearing);
                break;

            case HearingOutcome.ExpertiseOrdonnee:
                caseEntity.Status = CaseStatus.Expertise;
                caseEntity.UpdatedAt = now;

                if (request.ExpertIntermediaryId.HasValue)
                {
                    await AddExpertIntermediaryAsync(caseEntity, request.ExpertIntermediaryId.Value, now, cancellationToken);
                }

                break;

            case HearingOutcome.JugementPrononce:
                caseEntity.Status = CaseStatus.Jugee;
                caseEntity.UpdatedAt = now;
                break;

            case HearingOutcome.Radiation:
            case HearingOutcome.Desistement:
                caseEntity.Status = CaseStatus.Cloturee;
                caseEntity.ClosedAt = now;
                caseEntity.UpdatedAt = now;
                break;
        }

        await _unitOfWork.Hearings.UpdateAsync(hearing);
        await _unitOfWork.Cases.UpdateAsync(caseEntity);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Hearing),
            hearing.HearingId,
            $"Hearing outcome set to {outcome} for case {caseEntity.ReferenceNumber}.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task AddExpertIntermediaryAsync(
        Case caseEntity,
        int expertIntermediaryId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var intermediary = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .FirstOrDefaultAsync(i => i.IntermediaryId == expertIntermediaryId && i.IsActive, cancellationToken);

        if (intermediary is null)
        {
            throw new NotFoundException(nameof(Intermediary), expertIntermediaryId);
        }

        if (intermediary.IntermediaryType != IntermediaryType.Expert)
        {
            throw new BadRequestException("Intermediary must be an expert.");
        }

        var alreadyAssigned = await _unitOfWork.Repository<CaseIntermediary>()
            .Query()
            .AnyAsync(
                ci => ci.CaseId == caseEntity.CaseId &&
                      ci.IntermediaryId == expertIntermediaryId &&
                      ci.RoleInCase == IntermediaryRole.ExpertDesigne,
                cancellationToken);

        if (alreadyAssigned)
        {
            return;
        }

        var caseIntermediary = new CaseIntermediary
        {
            CaseId = caseEntity.CaseId,
            IntermediaryId = expertIntermediaryId,
            RoleInCase = IntermediaryRole.ExpertDesigne,
            AssignedDate = now,
            CreatedAt = now
        };

        await _unitOfWork.Repository<CaseIntermediary>().AddAsync(caseIntermediary);
    }
}
