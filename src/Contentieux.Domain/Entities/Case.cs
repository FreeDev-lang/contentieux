using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Case : BaseEntity
{
    public int CaseId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public int? ParentCaseId { get; set; }
    public int DirectionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CaseStatus Status { get; set; } = CaseStatus.Ouverte;
    public CaseNature CaseNature { get; set; }
    public DateTime FilingDate { get; set; }
    public int FilingYear { get; private set; }
    public int CategoryId { get; set; }
    public int CourtId { get; set; }
    public OurRole OurRole { get; set; }
    public decimal? FinancialStake { get; set; }
    public string? Notes { get; set; }
    public int CreatedBy { get; set; }
    public int? AssignedTo { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime? ArchivedAt { get; set; }

    public Case? ParentCase { get; set; }
    public ICollection<Case> ChildCases { get; set; } = new List<Case>();
    public Direction Direction { get; set; } = null!;
    public CaseCategory Category { get; set; } = null!;
    public Court Court { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public User? AssignedToUser { get; set; }
    public ICollection<CaseParty> CaseParties { get; set; } = new List<CaseParty>();
    public ICollection<CaseIntermediary> CaseIntermediaries { get; set; } = new List<CaseIntermediary>();
    public ICollection<Hearing> Hearings { get; set; } = new List<Hearing>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<Correspondence> Correspondences { get; set; } = new List<Correspondence>();
    public ICollection<LegalServing> LegalServings { get; set; } = new List<LegalServing>();
    public ICollection<Deadline> Deadlines { get; set; } = new List<Deadline>();
    public Judgment? Judgment { get; set; }
}
