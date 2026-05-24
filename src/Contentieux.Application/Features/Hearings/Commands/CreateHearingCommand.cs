using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Hearings.Commands;

[RequirePermission("hearings.create")]
public class CreateHearingCommand : IRequest<int>
{
    public int CaseId { get; set; }
    public DateTime HearingDate { get; set; }
    public string HearingType { get; set; } = string.Empty;
    public string? CourtRoom { get; set; }
}
