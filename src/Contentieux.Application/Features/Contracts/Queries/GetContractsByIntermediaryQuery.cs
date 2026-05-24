using Contentieux.Application.Features.Contracts.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Contracts.Queries;

public class GetContractsByIntermediaryQuery : IRequest<List<ContractDto>>
{
    public int IntermediaryId { get; set; }
}
