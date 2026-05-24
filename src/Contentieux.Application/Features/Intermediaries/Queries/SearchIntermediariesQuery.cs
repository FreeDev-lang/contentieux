using Contentieux.Application.Features.Intermediaries.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Intermediaries.Queries;

public class SearchIntermediariesQuery : IRequest<List<IntermediaryDto>>
{
    public string Search { get; set; } = string.Empty;
    public string? Type { get; set; }
}
