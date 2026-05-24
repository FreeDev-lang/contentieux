namespace Contentieux.Application.Features.Cases.Dtos;

public class CreateCasePartyRequest
{
    public int? PartyId { get; set; }
    public string? FullName { get; set; }
    public string? PartyType { get; set; }
    public string? Nin { get; set; }
    public string RoleInCase { get; set; } = string.Empty;
}
