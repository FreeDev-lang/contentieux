using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Contract
{
    public int ContractId { get; set; }
    public int IntermediaryId { get; set; }
    public string ContractNumber { get; set; } = string.Empty;
    public ContractType ContractType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public FeeType FeeType { get; set; }
    public decimal? FeeAmount { get; set; }
    public string? Description { get; set; }
    public int? DocumentId { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public Intermediary Intermediary { get; set; } = null!;
    public Document? Document { get; set; }
    public User CreatedByUser { get; set; } = null!;
}
