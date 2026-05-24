using Contentieux.Application.Features.Hearings.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Hearings.Queries;

public class GetCalendarQuery : IRequest<List<CalendarEventDto>>
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
}
