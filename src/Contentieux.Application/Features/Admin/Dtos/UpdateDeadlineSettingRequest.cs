namespace Contentieux.Application.Features.Admin.Dtos;

public class UpdateDeadlineSettingRequest
{
    public int DurationDays { get; set; }
    public string AlertDaysBefore { get; set; } = string.Empty;
    public string? Description { get; set; }
}
