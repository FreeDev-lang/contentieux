using MediatR;

namespace Contentieux.Application.Features.Deadlines.Commands;

public class TreatDeadlineCommand : IRequest<Unit>
{
    public int DeadlineId { get; set; }
    public DateTime TreatedDate { get; set; }
}
