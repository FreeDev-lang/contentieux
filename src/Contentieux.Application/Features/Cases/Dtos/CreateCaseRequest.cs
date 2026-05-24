namespace Contentieux.Application.Features.Cases.Dtos;

public class CreateCaseRequest
{
    public string ReferenceNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CaseNature { get; set; } = string.Empty;
    public DateTime FilingDate { get; set; }
    public int CategoryId { get; set; }
    public int CourtId { get; set; }
    public string OurRole { get; set; } = string.Empty;
    public decimal? FinancialStake { get; set; }
    public string? Notes { get; set; }
    public int? ParentCaseId { get; set; }
    public List<CreateCasePartyRequest> Parties { get; set; } = new();
    public List<CreateCaseIntermediaryRequest> IntermediaryIds { get; set; } = new();
}
