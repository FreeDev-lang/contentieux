using Contentieux.Application.Features.Correspondences.Commands;
using Contentieux.Application.Features.Correspondences.Dtos;
using Contentieux.Application.Features.Correspondences.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1")]
[Authorize]
public class CorrespondencesController : ApiController
{
    [HttpGet("cases/{caseId:int}/correspondences")]
    public async Task<ActionResult<List<CorrespondenceDto>>> GetCorrespondencesByCase(int caseId)
    {
        var result = await Mediator.Send(new GetCorrespondencesByCaseQuery { CaseId = caseId });
        return Ok(result);
    }

    [HttpPost("cases/{caseId:int}/correspondences")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> CreateCorrespondence(int caseId, [FromBody] CreateCorrespondenceRequest request)
    {
        var correspondenceId = await Mediator.Send(new CreateCorrespondenceCommand
        {
            CaseId = caseId,
            Direction = request.Direction,
            CorrespondenceDate = request.CorrespondenceDate,
            ReceivedDate = request.ReceivedDate,
            Subject = request.Subject,
            Sender = request.Sender,
            Recipient = request.Recipient,
            DeliveryMethod = request.DeliveryMethod,
            TrackingNumber = request.TrackingNumber,
            ContentSummary = request.ContentSummary
        });

        return CreatedAtAction(nameof(GetCorrespondencesByCase), new { caseId }, correspondenceId);
    }
}
