using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Deadline
{
    public int DeadlineId { get; set; }
    public int CaseId { get; set; }
    public int? JudgmentId { get; set; }
    public DeadlineType DeadlineType { get; set; }
    public DateTime StartDate { get; set; }
    public int DurationDays { get; set; }
    public DateTime EndDate { get; set; }
    public DeadlineStatus Status { get; set; } = DeadlineStatus.Actif;
    public DateTime? TreatedDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public Case Case { get; set; } = null!;
    public Judgment? Judgment { get; set; }
}
