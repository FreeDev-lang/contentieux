using Contentieux.Application.Features.ReferenceData.Dtos;
using MediatR;

namespace Contentieux.Application.Features.ReferenceData.Queries;

public class GetDirectionsLookupQuery : IRequest<List<DirectionLookupDto>>
{
}
