using Contentieux.Application.Features.LegalServings.Commands;
using Contentieux.Application.Features.LegalServings.Dtos;
using Contentieux.Application.Features.LegalServings.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1")]
[Authorize]
public class LegalServingsController : ApiController
{
    [HttpGet("cases/{caseId:int}/servings")]
    public async Task<ActionResult<List<LegalServingDto>>> GetServingsByCase(int caseId)
    {
        var result = await Mediator.Send(new GetServingsByCaseQuery { CaseId = caseId });
        return Ok(result);
    }

    [HttpPost("cases/{caseId:int}/servings")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> CreateLegalServing(int caseId, [FromBody] CreateLegalServingRequest request)
    {
        var servingId = await Mediator.Send(new CreateLegalServingCommand
        {
            CaseId = caseId,
            IntermediaryId = request.IntermediaryId,
            ServingType = request.ServingType,
            ServingDate = request.ServingDate,
            ServedTo = request.ServedTo,
            ServedDocument = request.ServedDocument,
            IsSuccessful = request.IsSuccessful,
            FailureReason = request.FailureReason,
            TriggersDeadline = request.TriggersDeadline,
            PvNumber = request.PvNumber
        });

        return CreatedAtAction(nameof(GetServingsByCase), new { caseId }, servingId);
    }
}
