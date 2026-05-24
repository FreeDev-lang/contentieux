using Contentieux.Application.Features.ReferenceData.Dtos;
using MediatR;

namespace Contentieux.Application.Features.ReferenceData.Queries;

public class GetCourtsQuery : IRequest<List<CourtLookupDto>>
{
}
