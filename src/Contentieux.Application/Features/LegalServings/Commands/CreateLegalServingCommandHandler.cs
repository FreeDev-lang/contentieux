using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.LegalServings.Commands;

public class CreateLegalServingCommandHandler : IRequestHandler<CreateLegalServingCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDeadlineCalculatorService _deadlineCalculatorService;
    private readonly IAuditService _auditService;

    public CreateLegalServingCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IDeadlineCalculatorService deadlineCalculatorService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _deadlineCalculatorService = deadlineCalculatorService;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreateLegalServingCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<ServingType>(request.ServingType, true, out var servingType))
        {
            throw new BadRequestException("Invalid serving type.");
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

        var serving = new LegalServing
        {
            CaseId = request.CaseId,
            IntermediaryId = request.IntermediaryId,
            ServingType = servingType,
            ServingDate = request.ServingDate,
            ServedTo = request.ServedTo,
            ServedDocument = request.ServedDocument,
            IsSuccessful = request.IsSuccessful,
            FailureReason = request.FailureReason,
            TriggersDeadline = request.TriggersDeadline,
            PvNumber = request.PvNumber,
            CreatedBy = _currentUserService.UserId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Repository<LegalServing>().AddAsync(serving);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (request.TriggersDeadline)
        {
            var judgment = await _unitOfWork.Repository<Judgment>()
                .Query()
                .FirstOrDefaultAsync(j => j.CaseId == request.CaseId, cancellationToken);

            if (judgment is not null && !judgment.NotificationDate.HasValue)
            {
                judgment.NotificationDate = request.ServingDate;
                judgment.UpdatedAt = DateTime.UtcNow;

                await _unitOfWork.Repository<Judgment>().UpdateAsync(judgment);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await _deadlineCalculatorService.CalculateAndCreateDeadlinesAsync(
                    judgment.JudgmentId,
                    request.ServingDate);
            }
        }

        await _auditService.LogAsync(AuditAction.Create, "legal_serving", serving.ServingId, $"Created legal serving for: {serving.ServedTo}");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return serving.ServingId;
    }
}
