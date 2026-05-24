using Contentieux.Application.Features.Reports.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Reports.Queries;

public class GetDashboardQuery : IRequest<DashboardDto>
{
}
