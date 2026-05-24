using Contentieux.Application.Features.Hearings.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Hearings.Queries;

public class GetUpcomingHearingsQuery : IRequest<List<HearingDto>>
{
}
