namespace Contentieux.Application.Features.Deadlines.Dtos;

public class DeadlineDto
{
    public int DeadlineId { get; set; }
    public int CaseId { get; set; }
    public string CaseReference { get; set; } = string.Empty;
    public string CaseTitle { get; set; } = string.Empty;
    public int? JudgmentId { get; set; }
    public string DeadlineType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public int DurationDays { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? TreatedDate { get; set; }
    public int DaysRemaining { get; set; }
    public string? Notes { get; set; }
}
