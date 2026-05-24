using Contentieux.Application.Features.Notifications.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Notifications.Queries;

public class GetUnreadCountQuery : IRequest<UnreadCountDto>
{
}
