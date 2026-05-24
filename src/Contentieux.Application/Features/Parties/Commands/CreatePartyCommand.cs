using MediatR;

namespace Contentieux.Application.Features.Parties.Commands;

public class CreatePartyCommand : IRequest<int>
{
    public string PartyType { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Nin { get; set; }
    public string? RcNumber { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Notes { get; set; }
}
