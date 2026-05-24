namespace Contentieux.Application.Features.Cases.Dtos;

public class CaseDetailDto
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
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public int? ParentCaseId { get; set; }
    public string? ParentCaseReference { get; set; }
    public string? AssignedToName { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime? ClosedAt { get; set; }
    public DateTime? ArchivedAt { get; set; }
    public List<CasePartyDto> Parties { get; set; } = new();
    public List<CaseIntermediaryDto> Intermediaries { get; set; } = new();
    public DateTime UpdatedAt { get; set; }
}
