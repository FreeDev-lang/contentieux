using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class DeadlineSetting
{
    public int SettingId { get; set; }
    public DeadlineType DeadlineType { get; set; }
    public int DurationDays { get; set; }
    public string AlertDaysBefore { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User? UpdatedByUser { get; set; }
}
