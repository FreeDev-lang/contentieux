using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Correspondence
{
    public int CorrespondenceId { get; set; }
    public int CaseId { get; set; }
    public CorrespondenceDirection Direction { get; set; }
    public DateTime CorrespondenceDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Sender { get; set; }
    public string? Recipient { get; set; }
    public DeliveryMethod DeliveryMethod { get; set; }
    public string? TrackingNumber { get; set; }
    public string? ContentSummary { get; set; }
    public int? DocumentId { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public Case Case { get; set; } = null!;
    public Document? Document { get; set; }
    public User CreatedByUser { get; set; } = null!;
}
