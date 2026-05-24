using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Cases.Commands;

[RequirePermission("cases.update")]
public class RemoveCaseIntermediaryCommand : IRequest<Unit>
{
    public int CaseId { get; set; }
    public int CaseIntermediaryId { get; set; }
}
