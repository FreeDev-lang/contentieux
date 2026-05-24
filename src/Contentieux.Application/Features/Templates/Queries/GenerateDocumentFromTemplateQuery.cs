using MediatR;

namespace Contentieux.Application.Features.Templates.Queries;

public class GenerateDocumentFromTemplateQuery : IRequest<string>
{
    public int TemplateId { get; set; }
    public int CaseId { get; set; }
}
