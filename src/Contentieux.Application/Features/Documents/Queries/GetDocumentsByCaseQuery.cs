using Contentieux.Application.Features.Documents.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Documents.Queries;

public class GetDocumentsByCaseQuery : IRequest<List<DocumentDto>>
{
    public int CaseId { get; set; }
}
