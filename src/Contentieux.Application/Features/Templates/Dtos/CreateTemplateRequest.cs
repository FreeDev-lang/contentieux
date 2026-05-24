namespace Contentieux.Application.Features.Templates.Dtos;

public class CreateTemplateRequest
{
    public string TemplateName { get; set; } = string.Empty;
    public string TemplateCategory { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Placeholders { get; set; }
}
