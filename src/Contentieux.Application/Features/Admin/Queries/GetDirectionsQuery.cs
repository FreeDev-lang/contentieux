using Contentieux.Application.Features.Admin.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Admin.Queries;

public class GetDirectionsQuery : IRequest<List<DirectionDto>>
{
}
