namespace Contentieux.Application.Features.Correspondences.Dtos;

public class CorrespondenceDto
{
    public int CorrespondenceId { get; set; }
    public int CaseId { get; set; }
    public string Direction { get; set; } = string.Empty;
    public DateTime CorrespondenceDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Sender { get; set; }
    public string? Recipient { get; set; }
    public string DeliveryMethod { get; set; } = string.Empty;
    public string? TrackingNumber { get; set; }
    public string? ContentSummary { get; set; }
    public int? DocumentId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
