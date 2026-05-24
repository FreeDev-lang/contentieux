using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Parties.Commands;
using Contentieux.Application.Features.Parties.Dtos;
using Contentieux.Application.Features.Parties.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/parties")]
[Authorize]
public class PartiesController : ApiController
{
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<PartyDto>>> GetParties(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null)
    {
        var result = await Mediator.Send(new GetPartiesQuery
        {
            Page = page,
            PageSize = pageSize,
            Search = search
        });

        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<PartyDto>>> SearchParties([FromQuery] string q)
    {
        var result = await Mediator.Send(new SearchPartiesQuery { Search = q });
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PartyDto>> GetPartyById(int id)
    {
        var result = await Mediator.Send(new GetPartyByIdQuery { PartyId = id });
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> CreateParty([FromBody] CreatePartyRequest request)
    {
        var partyId = await Mediator.Send(new CreatePartyCommand
        {
            PartyType = request.PartyType,
            FullName = request.FullName,
            Nin = request.Nin,
            RcNumber = request.RcNumber,
            Address = request.Address,
            Phone = request.Phone,
            Email = request.Email,
            Notes = request.Notes
        });

        return CreatedAtAction(nameof(GetPartyById), new { id = partyId }, partyId);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<IActionResult> UpdateParty(int id, [FromBody] UpdatePartyRequest request)
    {
        await Mediator.Send(new UpdatePartyCommand
        {
            PartyId = id,
            PartyType = request.PartyType,
            FullName = request.FullName,
            Nin = request.Nin,
            RcNumber = request.RcNumber,
            Address = request.Address,
            Phone = request.Phone,
            Email = request.Email,
            Notes = request.Notes
        });

        return NoContent();
    }
}
