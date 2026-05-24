using Contentieux.Application.Features.LegalServings.Dtos;
using Contentieux.Domain.Entities;

namespace Contentieux.Application.Features.LegalServings;

internal static class LegalServingMapper
{
    public static LegalServingDto ToDto(LegalServing serving)
    {
        return new LegalServingDto
        {
            ServingId = serving.ServingId,
            CaseId = serving.CaseId,
            CaseReference = serving.Case.ReferenceNumber,
            IntermediaryId = serving.IntermediaryId,
            IntermediaryName = serving.Intermediary.FullName,
            ServingType = serving.ServingType.ToString(),
            ServingDate = serving.ServingDate,
            ServedTo = serving.ServedTo,
            ServedDocument = serving.ServedDocument,
            IsSuccessful = serving.IsSuccessful,
            FailureReason = serving.FailureReason,
            TriggersDeadline = serving.TriggersDeadline,
            PvNumber = serving.PvNumber,
            DocumentId = serving.DocumentId,
            CreatedByName = serving.CreatedByUser.FullName,
            CreatedAt = serving.CreatedAt
        };
    }
}
