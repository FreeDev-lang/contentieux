using MediatR;

namespace Contentieux.Application.Features.Correspondences.Commands;

public class CreateCorrespondenceCommand : IRequest<int>
{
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
}
