using Contentieux.Application.Features.Templates.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Templates.Queries;

public class GetTemplatesQuery : IRequest<List<TemplateDto>>
{
    public string? Category { get; set; }
    public bool ActiveOnly { get; set; } = true;
}
