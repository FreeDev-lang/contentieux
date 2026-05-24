using Contentieux.Application.Features.Parties.Dtos;
using Contentieux.Domain.Entities;

namespace Contentieux.Application.Features.Parties;

internal static class PartyMapper
{
    public static PartyDto ToDto(Party party, int caseCount)
    {
        return new PartyDto
        {
            PartyId = party.PartyId,
            PartyType = party.PartyType.ToString(),
            FullName = party.FullName,
            Nin = party.Nin,
            RcNumber = party.RcNumber,
            Address = party.Address,
            Phone = party.Phone,
            Email = party.Email,
            Notes = party.Notes,
            CreatedAt = party.CreatedAt,
            CaseCount = caseCount
        };
    }
}
