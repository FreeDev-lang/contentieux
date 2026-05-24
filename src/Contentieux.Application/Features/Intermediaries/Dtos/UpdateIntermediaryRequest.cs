namespace Contentieux.Application.Features.Intermediaries.Dtos;

public class UpdateIntermediaryRequest
{
    public string FullName { get; set; } = string.Empty;
    public string? Speciality { get; set; }
    public string? BarAssociation { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? BankAccount { get; set; }
    public string? Notes { get; set; }
}
