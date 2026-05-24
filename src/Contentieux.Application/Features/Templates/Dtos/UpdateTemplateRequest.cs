namespace Contentieux.Application.Features.Templates.Dtos;

public class UpdateTemplateRequest
{
    public string TemplateName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Placeholders { get; set; }
    public bool IsActive { get; set; }
}
