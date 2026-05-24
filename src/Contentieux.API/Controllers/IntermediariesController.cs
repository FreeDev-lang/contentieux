using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Intermediaries.Commands;
using Contentieux.Application.Features.Intermediaries.Dtos;
using Contentieux.Application.Features.Intermediaries.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/intermediaries")]
[Authorize]
public class IntermediariesController : ApiController
{
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<IntermediaryDto>>> GetIntermediaries(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? type = null,
        [FromQuery] string? search = null)
    {
        var result = await Mediator.Send(new GetIntermediariesQuery
        {
            Page = page,
            PageSize = pageSize,
            Type = type,
            Search = search
        });

        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<IntermediaryDto>>> SearchIntermediaries(
        [FromQuery] string q,
        [FromQuery] string? type = null)
    {
        var result = await Mediator.Send(new SearchIntermediariesQuery
        {
            Search = q,
            Type = type
        });

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<IntermediaryDetailDto>> GetIntermediaryById(int id)
    {
        var result = await Mediator.Send(new GetIntermediaryByIdQuery { IntermediaryId = id });
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> CreateIntermediary([FromBody] CreateIntermediaryRequest request)
    {
        var intermediaryId = await Mediator.Send(new CreateIntermediaryCommand
        {
            IntermediaryType = request.IntermediaryType,
            FullName = request.FullName,
            LicenseNumber = request.LicenseNumber,
            Speciality = request.Speciality,
            BarAssociation = request.BarAssociation,
            Address = request.Address,
            Phone = request.Phone,
            Email = request.Email,
            BankAccount = request.BankAccount,
            Notes = request.Notes
        });

        return CreatedAtAction(nameof(GetIntermediaryById), new { id = intermediaryId }, intermediaryId);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<IActionResult> UpdateIntermediary(int id, [FromBody] UpdateIntermediaryRequest request)
    {
        await Mediator.Send(new UpdateIntermediaryCommand
        {
            IntermediaryId = id,
            FullName = request.FullName,
            Speciality = request.Speciality,
            BarAssociation = request.BarAssociation,
            Address = request.Address,
            Phone = request.Phone,
            Email = request.Email,
            BankAccount = request.BankAccount,
            Notes = request.Notes
        });

        return NoContent();
    }
}
