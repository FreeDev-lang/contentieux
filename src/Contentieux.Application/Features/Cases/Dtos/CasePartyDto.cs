namespace Contentieux.Application.Features.Cases.Dtos;

public class CasePartyDto
{
    public int CasePartyId { get; set; }
    public int PartyId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PartyType { get; set; } = string.Empty;
    public string RoleInCase { get; set; } = string.Empty;
    public string? Nin { get; set; }
    public string? Notes { get; set; }
}
