using Contentieux.Application.Features.Correspondences.Dtos;
using Contentieux.Domain.Entities;

namespace Contentieux.Application.Features.Correspondences;

internal static class CorrespondenceMapper
{
    public static CorrespondenceDto ToDto(Correspondence correspondence)
    {
        return new CorrespondenceDto
        {
            CorrespondenceId = correspondence.CorrespondenceId,
            CaseId = correspondence.CaseId,
            Direction = correspondence.Direction.ToString(),
            CorrespondenceDate = correspondence.CorrespondenceDate,
            ReceivedDate = correspondence.ReceivedDate,
            Subject = correspondence.Subject,
            Sender = correspondence.Sender,
            Recipient = correspondence.Recipient,
            DeliveryMethod = correspondence.DeliveryMethod.ToString(),
            TrackingNumber = correspondence.TrackingNumber,
            ContentSummary = correspondence.ContentSummary,
            DocumentId = correspondence.DocumentId,
            CreatedByName = correspondence.CreatedByUser.FullName,
            CreatedAt = correspondence.CreatedAt
        };
    }
}
