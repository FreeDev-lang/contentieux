using Contentieux.Application.Features.Deadlines.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Deadlines.Queries;

public class GetDeadlinesByCaseQuery : IRequest<List<DeadlineDto>>
{
    public int CaseId { get; set; }
}
