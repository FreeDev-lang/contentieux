using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class CaseParty
{
    public int CasePartyId { get; set; }
    public int CaseId { get; set; }
    public int PartyId { get; set; }
    public RoleInCase RoleInCase { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public Case Case { get; set; } = null!;
    public Party Party { get; set; } = null!;
}
