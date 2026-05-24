using Contentieux.Application.Features.Cases.Dtos;
using Contentieux.Application.Features.Intermediaries.Dtos;
using Contentieux.Application.Features.Parties.Dtos;

namespace Contentieux.Application.Features.Search.Dtos;

public class GlobalSearchResultDto
{
    public List<CaseListDto> Cases { get; set; } = [];
    public List<PartyDto> Parties { get; set; } = [];
    public List<IntermediaryDto> Intermediaries { get; set; } = [];
}
