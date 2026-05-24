using Contentieux.Application.Features.Deadlines.Commands;
using Contentieux.Application.Features.Deadlines.Dtos;
using Contentieux.Application.Features.Deadlines.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/deadlines")]
[Authorize]
public class DeadlinesController : ApiController
{
    [HttpGet]
    public async Task<ActionResult<List<DeadlineDto>>> GetActiveDeadlines()
    {
        var result = await Mediator.Send(new GetActiveDeadlinesQuery());
        return Ok(result);
    }

    [HttpGet("case/{caseId:int}")]
    public async Task<ActionResult<List<DeadlineDto>>> GetDeadlinesByCase(int caseId)
    {
        var result = await Mediator.Send(new GetDeadlinesByCaseQuery { CaseId = caseId });
        return Ok(result);
    }

    [HttpPatch("{id:int}/treat")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<IActionResult> TreatDeadline(int id, [FromBody] TreatDeadlineRequest request)
    {
        await Mediator.Send(new TreatDeadlineCommand
        {
            DeadlineId = id,
            TreatedDate = request.TreatedDate
        });

        return NoContent();
    }
}
