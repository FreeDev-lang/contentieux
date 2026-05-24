namespace Contentieux.Application.Features.Cases.Dtos;

public class UpdateCaseRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public int CourtId { get; set; }
    public string OurRole { get; set; } = string.Empty;
    public decimal? FinancialStake { get; set; }
    public string? Notes { get; set; }
    public int? AssignedTo { get; set; }
}
