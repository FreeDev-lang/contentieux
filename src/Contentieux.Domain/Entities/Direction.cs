namespace Contentieux.Domain.Entities;

public class Direction
{
    public int DirectionId { get; set; }
    public string DirectionName { get; set; } = string.Empty;
    public string DirectionCode { get; set; } = string.Empty;
    public string? Wilaya { get; set; }
    public bool IsCentral { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Case> Cases { get; set; } = new List<Case>();
}
