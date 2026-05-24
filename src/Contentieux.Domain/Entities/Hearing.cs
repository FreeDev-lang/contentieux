using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Hearing : BaseEntity
{
    public int HearingId { get; set; }
    public int CaseId { get; set; }
    public DateTime HearingDate { get; set; }
    public HearingType HearingType { get; set; }
    public string? CourtRoom { get; set; }
    public HearingOutcome? Outcome { get; set; }
    public string? OutcomeNotes { get; set; }
    public int? NextHearingId { get; set; }
    public bool? IsAttended { get; set; }
    public int CreatedBy { get; set; }

    public Case Case { get; set; } = null!;
    public Hearing? NextHearing { get; set; }
    public User CreatedByUser { get; set; } = null!;
}
