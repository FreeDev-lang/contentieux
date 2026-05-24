using Contentieux.Application.Features.Hearings.Commands;
using Contentieux.Application.Features.Hearings.Dtos;
using Contentieux.Application.Features.Hearings.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1")]
[Authorize]
public class HearingsController : ApiController
{
    [HttpGet("cases/{caseId:int}/hearings")]
    public async Task<ActionResult<List<HearingDto>>> GetHearingsByCase(int caseId)
    {
        var result = await Mediator.Send(new GetHearingsByCaseQuery { CaseId = caseId });
        return Ok(result);
    }

    [HttpPost("cases/{caseId:int}/hearings")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> CreateHearing(int caseId, [FromBody] CreateHearingRequest request)
    {
        var hearingId = await Mediator.Send(new CreateHearingCommand
        {
            CaseId = caseId,
            HearingDate = request.HearingDate,
            HearingType = request.HearingType,
            CourtRoom = request.CourtRoom
        });

        return CreatedAtAction(nameof(GetHearingsByCase), new { caseId }, hearingId);
    }

    [HttpPut("hearings/{id:int}")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<IActionResult> UpdateHearingOutcome(int id, [FromBody] UpdateHearingOutcomeRequest request)
    {
        await Mediator.Send(new UpdateHearingOutcomeCommand
        {
            HearingId = id,
            Outcome = request.Outcome,
            OutcomeNotes = request.OutcomeNotes,
            NextHearingDate = request.NextHearingDate,
            ExpertIntermediaryId = request.ExpertIntermediaryId
        });

        return NoContent();
    }

    [HttpGet("hearings/calendar")]
    public async Task<ActionResult<List<CalendarEventDto>>> GetCalendar(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        var result = await Mediator.Send(new GetCalendarQuery
        {
            From = from,
            To = to
        });

        return Ok(result);
    }

    [HttpGet("hearings/upcoming")]
    public async Task<ActionResult<List<HearingDto>>> GetUpcomingHearings()
    {
        var result = await Mediator.Send(new GetUpcomingHearingsQuery());
        return Ok(result);
    }
}
