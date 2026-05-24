using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Notifications.Commands;
using Contentieux.Application.Features.Notifications.Dtos;
using Contentieux.Application.Features.Notifications.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/notifications")]
[Authorize]
public class NotificationsController : ApiController
{
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<NotificationDto>>> GetNotifications(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool unreadOnly = false)
    {
        var result = await Mediator.Send(new GetNotificationsQuery
        {
            Page = page,
            PageSize = pageSize,
            UnreadOnly = unreadOnly
        });

        return Ok(result);
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<UnreadCountDto>> GetUnreadCount()
    {
        var result = await Mediator.Send(new GetUnreadCountQuery());
        return Ok(result);
    }

    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllNotificationsRead()
    {
        await Mediator.Send(new MarkAllNotificationsReadCommand());
        return NoContent();
    }

    [HttpPatch("{id:int}/read")]
    public async Task<IActionResult> MarkNotificationRead(int id)
    {
        await Mediator.Send(new MarkNotificationReadCommand { NotificationId = id });
        return NoContent();
    }
}
