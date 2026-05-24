using MediatR;

namespace Contentieux.Application.Features.Templates.Commands;

public class CreateTemplateCommand : IRequest<int>
{
    public string TemplateName { get; set; } = string.Empty;
    public string TemplateCategory { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Placeholders { get; set; }
}
