namespace Contentieux.Application.Features.Parties.Dtos;

public class PartyDto
{
    public int PartyId { get; set; }
    public string PartyType { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Nin { get; set; }
    public string? RcNumber { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CaseCount { get; set; }
}
