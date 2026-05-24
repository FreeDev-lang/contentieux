using Contentieux.Application.Features.ReferenceData.Dtos;
using MediatR;

namespace Contentieux.Application.Features.ReferenceData.Queries;

public class GetCategoriesQuery : IRequest<List<CategoryLookupDto>>
{
}
