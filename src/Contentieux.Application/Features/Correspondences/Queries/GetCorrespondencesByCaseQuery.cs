using Contentieux.Application.Features.Correspondences.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Correspondences.Queries;

public class GetCorrespondencesByCaseQuery : IRequest<List<CorrespondenceDto>>
{
    public int CaseId { get; set; }
}
