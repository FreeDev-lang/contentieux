namespace Contentieux.Domain.Entities;

public class CaseCategory
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int? ParentCategoryId { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public CaseCategory? ParentCategory { get; set; }
    public ICollection<CaseCategory> SubCategories { get; set; } = new List<CaseCategory>();
    public ICollection<Case> Cases { get; set; } = new List<Case>();
}
