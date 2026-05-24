namespace Contentieux.Application.Features.Cases.Dtos;

public class CaseListDto
{
    public int CaseId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CaseNature { get; set; } = string.Empty;
    public DateTime FilingDate { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CourtName { get; set; } = string.Empty;
    public string OurRole { get; set; } = string.Empty;
    public string DirectionName { get; set; } = string.Empty;
    public decimal? FinancialStake { get; set; }
    public DateTime CreatedAt { get; set; }
}
