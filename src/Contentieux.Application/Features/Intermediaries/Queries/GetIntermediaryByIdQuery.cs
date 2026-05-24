using Contentieux.Application.Features.Intermediaries.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Intermediaries.Queries;

public class GetIntermediaryByIdQuery : IRequest<IntermediaryDetailDto>
{
    public int IntermediaryId { get; set; }
}
