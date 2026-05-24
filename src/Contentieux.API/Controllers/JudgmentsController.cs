using Contentieux.Application.Features.Judgments.Commands;
using Contentieux.Application.Features.Judgments.Dtos;
using Contentieux.Application.Features.Judgments.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1")]
[Authorize]
public class JudgmentsController : ApiController
{
    [HttpPost("cases/{caseId:int}/judgment")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> CreateJudgment(int caseId, [FromBody] CreateJudgmentRequest request)
    {
        var judgmentId = await Mediator.Send(new CreateJudgmentCommand
        {
            CaseId = caseId,
            JudgmentDate = request.JudgmentDate,
            JudgmentNumber = request.JudgmentNumber,
            DecisionSummary = request.DecisionSummary,
            Result = request.Result,
            FinancialImpactType = request.FinancialImpactType,
            Amount = request.Amount,
            IsContradictory = request.IsContradictory,
            IsExecutable = request.IsExecutable
        });

        return CreatedAtAction(nameof(GetJudgmentByCase), new { caseId }, judgmentId);
    }

    [HttpGet("cases/{caseId:int}/judgment")]
    public async Task<ActionResult<JudgmentDto?>> GetJudgmentByCase(int caseId)
    {
        var result = await Mediator.Send(new GetJudgmentByCaseQuery { CaseId = caseId });
        return Ok(result);
    }

    [HttpPut("judgments/{id:int}/notification-date")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<IActionResult> SetNotificationDate(int id, [FromBody] SetNotificationDateRequest request)
    {
        await Mediator.Send(new SetNotificationDateCommand
        {
            JudgmentId = id,
            NotificationDate = request.NotificationDate
        });

        return NoContent();
    }
}
