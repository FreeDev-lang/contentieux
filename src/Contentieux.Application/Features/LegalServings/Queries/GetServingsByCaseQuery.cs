using Contentieux.Application.Features.LegalServings.Dtos;
using MediatR;

namespace Contentieux.Application.Features.LegalServings.Queries;

public class GetServingsByCaseQuery : IRequest<List<LegalServingDto>>
{
    public int CaseId { get; set; }
}
