namespace Contentieux.Application.Features.Admin.Dtos;

public class DeadlineSettingDto
{
    public int SettingId { get; set; }
    public string DeadlineType { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public string AlertDaysBefore { get; set; } = string.Empty;
    public string? Description { get; set; }
}
