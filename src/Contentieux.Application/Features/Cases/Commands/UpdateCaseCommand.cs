using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Cases.Commands;

[RequirePermission("cases.update")]
public class UpdateCaseCommand : IRequest<Unit>
{
    public int CaseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public int CourtId { get; set; }
    public string OurRole { get; set; } = string.Empty;
    public decimal? FinancialStake { get; set; }
    public string? Notes { get; set; }
    public int? AssignedTo { get; set; }
}
