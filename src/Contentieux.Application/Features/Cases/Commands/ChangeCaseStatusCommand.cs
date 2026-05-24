using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Cases.Commands;

[RequirePermission("cases.update")]
public class ChangeCaseStatusCommand : IRequest<Unit>
{
    public int CaseId { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
}
