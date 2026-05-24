using Contentieux.Application.Features.Hearings.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Hearings.Queries;

public class GetHearingsByCaseQuery : IRequest<List<HearingDto>>
{
    public int CaseId { get; set; }
}
