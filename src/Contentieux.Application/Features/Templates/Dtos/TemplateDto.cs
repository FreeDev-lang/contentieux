namespace Contentieux.Application.Features.Templates.Dtos;

public class TemplateDto
{
    public int TemplateId { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public string TemplateCategory { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Placeholders { get; set; }
    public bool IsActive { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
