using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Intermediary : BaseEntity
{
    public int IntermediaryId { get; set; }
    public IntermediaryType IntermediaryType { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string? Speciality { get; set; }
    public string? BarAssociation { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? BankAccount { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public ICollection<CaseIntermediary> CaseIntermediaries { get; set; } = new List<CaseIntermediary>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
