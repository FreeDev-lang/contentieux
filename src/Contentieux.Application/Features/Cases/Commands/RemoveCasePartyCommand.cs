using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Cases.Commands;

[RequirePermission("cases.update")]
public class RemoveCasePartyCommand : IRequest<Unit>
{
    public int CaseId { get; set; }
    public int CasePartyId { get; set; }
}
