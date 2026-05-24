using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Entities;

public class Template : BaseEntity
{
    public int TemplateId { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public TemplateCategory TemplateCategory { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? Placeholders { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }

    public User CreatedByUser { get; set; } = null!;
}
