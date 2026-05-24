using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Court
{
    public int CourtId { get; set; }
    public string CourtName { get; set; } = string.Empty;
    public CourtType CourtType { get; set; }
    public string City { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Case> Cases { get; set; } = new List<Case>();
}
