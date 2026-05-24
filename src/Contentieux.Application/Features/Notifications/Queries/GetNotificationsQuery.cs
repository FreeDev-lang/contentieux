using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Notifications.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Notifications.Queries;

public class GetNotificationsQuery : IRequest<PaginatedResponse<NotificationDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool UnreadOnly { get; set; }
}
