using Contentieux.Application.Features.Admin.Dtos;
using Contentieux.Domain.Entities;

namespace Contentieux.Application.Features.Admin;

internal static class AdminMapper
{
    public static UserDto ToUserDto(User user)
    {
        return new UserDto
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            RoleName = user.Role.RoleName,
            RoleDisplayName = user.Role.DisplayName,
            DirectionId = user.DirectionId,
            DirectionName = user.Direction.DirectionName,
            IsActive = user.IsActive,
            LastLogin = user.LastLogin,
            CreatedAt = user.CreatedAt
        };
    }

    public static DirectionDto ToDirectionDto(Direction direction, int userCount, int caseCount)
    {
        return new DirectionDto
        {
            DirectionId = direction.DirectionId,
            DirectionName = direction.DirectionName,
            DirectionCode = direction.DirectionCode,
            Wilaya = direction.Wilaya,
            IsCentral = direction.IsCentral,
            IsActive = direction.IsActive,
            UserCount = userCount,
            CaseCount = caseCount
        };
    }

    public static ActivityLogDto ToActivityLogDto(ActivityLog log)
    {
        return new ActivityLogDto
        {
            LogId = log.LogId,
            UserId = log.UserId,
            Username = log.User.Username,
            FullName = log.User.FullName,
            Action = log.Action.ToString(),
            EntityType = log.EntityType,
            EntityId = log.EntityId,
            Description = log.Description,
            CreatedAt = log.CreatedAt,
            IpAddress = log.IpAddress
        };
    }

    public static DeadlineSettingDto ToDeadlineSettingDto(DeadlineSetting setting)
    {
        return new DeadlineSettingDto
        {
            SettingId = setting.SettingId,
            DeadlineType = setting.DeadlineType.ToString(),
            DurationDays = setting.DurationDays,
            AlertDaysBefore = setting.AlertDaysBefore,
            Description = setting.Description
        };
    }
}
