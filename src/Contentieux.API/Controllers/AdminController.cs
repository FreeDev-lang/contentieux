using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Admin.Commands;
using Contentieux.Application.Features.Admin.Dtos;
using Contentieux.Application.Features.Admin.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/admin")]
[Authorize(Roles = "admin")]
public class AdminController : ApiController
{
    [HttpGet("users")]
    public async Task<ActionResult<PaginatedResponse<UserDto>>> GetUsers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] int? directionId = null,
        [FromQuery] int? roleId = null,
        [FromQuery] string? search = null)
    {
        var result = await Mediator.Send(new GetUsersQuery
        {
            Page = page,
            PageSize = pageSize,
            DirectionId = directionId,
            RoleId = roleId,
            Search = search
        });

        return Ok(result);
    }

    [HttpGet("users/{id:int}")]
    public async Task<ActionResult<UserDto>> GetUserById(int id)
    {
        var result = await Mediator.Send(new GetUserByIdQuery { UserId = id });
        return Ok(result);
    }

    [HttpPost("users")]
    public async Task<ActionResult<int>> CreateUser([FromBody] CreateUserRequest request)
    {
        var userId = await Mediator.Send(new CreateUserCommand
        {
            Username = request.Username,
            Email = request.Email,
            Password = request.Password,
            FullName = request.FullName,
            RoleId = request.RoleId,
            DirectionId = request.DirectionId
        });

        return CreatedAtAction(nameof(GetUserById), new { id = userId }, userId);
    }

    [HttpPut("users/{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        await Mediator.Send(new UpdateUserCommand
        {
            UserId = id,
            Email = request.Email,
            FullName = request.FullName,
            RoleId = request.RoleId,
            DirectionId = request.DirectionId,
            IsActive = request.IsActive
        });

        return NoContent();
    }

    [HttpGet("directions")]
    public async Task<ActionResult<List<DirectionDto>>> GetDirections()
    {
        var result = await Mediator.Send(new GetDirectionsQuery());
        return Ok(result);
    }

    [HttpGet("activity-log")]
    public async Task<ActionResult<PaginatedResponse<ActivityLogDto>>> GetActivityLog(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] int? userId = null,
        [FromQuery] string? action = null,
        [FromQuery] string? entityType = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null)
    {
        var result = await Mediator.Send(new GetActivityLogQuery
        {
            Page = page,
            PageSize = pageSize,
            UserId = userId,
            Action = action,
            EntityType = entityType,
            DateFrom = dateFrom,
            DateTo = dateTo
        });

        return Ok(result);
    }

    [HttpGet("deadline-settings")]
    public async Task<ActionResult<List<DeadlineSettingDto>>> GetDeadlineSettings()
    {
        var result = await Mediator.Send(new GetDeadlineSettingsQuery());
        return Ok(result);
    }

    [HttpPut("deadline-settings/{id:int}")]
    public async Task<IActionResult> UpdateDeadlineSetting(int id, [FromBody] UpdateDeadlineSettingRequest request)
    {
        await Mediator.Send(new UpdateDeadlineSettingCommand
        {
            SettingId = id,
            DurationDays = request.DurationDays,
            AlertDaysBefore = request.AlertDaysBefore,
            Description = request.Description
        });

        return NoContent();
    }
}
