using MediatR;

namespace Contentieux.Application.Features.Templates.Commands;

public class UpdateTemplateCommand : IRequest<Unit>
{
    public int TemplateId { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Placeholders { get; set; }
    public bool IsActive { get; set; }
}
