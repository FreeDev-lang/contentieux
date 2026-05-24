using Contentieux.Application.Features.Deadlines.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Deadlines.Queries;

public class GetActiveDeadlinesQuery : IRequest<List<DeadlineDto>>
{
}
