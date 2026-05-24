using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Admin.Commands;

public class UpdateDeadlineSettingCommandHandler : IRequestHandler<UpdateDeadlineSettingCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public UpdateDeadlineSettingCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(UpdateDeadlineSettingCommand request, CancellationToken cancellationToken)
    {
        var setting = await _unitOfWork.Repository<DeadlineSetting>()
            .Query()
            .FirstOrDefaultAsync(s => s.SettingId == request.SettingId, cancellationToken);

        if (setting is null)
        {
            throw new NotFoundException(nameof(DeadlineSetting), request.SettingId);
        }

        var oldValues = new
        {
            setting.DurationDays,
            setting.AlertDaysBefore,
            setting.Description
        };

        setting.DurationDays = request.DurationDays;
        setting.AlertDaysBefore = request.AlertDaysBefore;
        setting.Description = request.Description;
        setting.UpdatedBy = _currentUserService.UserId;
        setting.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<DeadlineSetting>().UpdateAsync(setting);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(DeadlineSetting),
            setting.SettingId,
            $"Deadline setting {setting.DeadlineType} updated.",
            oldValues,
            new
            {
                setting.DurationDays,
                setting.AlertDaysBefore,
                setting.Description
            });
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
