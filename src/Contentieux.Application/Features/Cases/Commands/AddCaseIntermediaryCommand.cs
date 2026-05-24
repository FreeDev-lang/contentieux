using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Cases.Commands;

[RequirePermission("cases.update")]
public class AddCaseIntermediaryCommand : IRequest<int>
{
    public int CaseId { get; set; }
    public int IntermediaryId { get; set; }
    public string RoleInCase { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
