using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Party : BaseEntity
{
    public int PartyId { get; set; }
    public PartyType PartyType { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Nin { get; set; }
    public string? RcNumber { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Notes { get; set; }

    public ICollection<CaseParty> CaseParties { get; set; } = new List<CaseParty>();
}
