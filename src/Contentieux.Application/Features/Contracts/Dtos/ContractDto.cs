namespace Contentieux.Application.Features.Contracts.Dtos;

public class ContractDto
{
    public int ContractId { get; set; }
    public int IntermediaryId { get; set; }
    public string IntermediaryName { get; set; } = string.Empty;
    public string ContractNumber { get; set; } = string.Empty;
    public string ContractType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string FeeType { get; set; } = string.Empty;
    public decimal? FeeAmount { get; set; }
    public string? Description { get; set; }
    public int? DocumentId { get; set; }
    public bool IsActive { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
