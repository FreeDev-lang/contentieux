using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Admin.Commands;

[RequirePermission("admin.settings")]
public class UpdateDeadlineSettingCommand : IRequest<Unit>
{
    public int SettingId { get; set; }
    public int DurationDays { get; set; }
    public string AlertDaysBefore { get; set; } = string.Empty;
    public string? Description { get; set; }
}
