using Contentieux.Application.Features.Contracts.Commands;
using Contentieux.Application.Features.Contracts.Dtos;
using Contentieux.Application.Features.Contracts.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/contracts")]
[Authorize]
public class ContractsController : ApiController
{
    [HttpGet("intermediary/{intermediaryId:int}")]
    public async Task<ActionResult<List<ContractDto>>> GetContractsByIntermediary(int intermediaryId)
    {
        var result = await Mediator.Send(new GetContractsByIntermediaryQuery { IntermediaryId = intermediaryId });
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> CreateContract([FromBody] CreateContractRequest request)
    {
        var contractId = await Mediator.Send(new CreateContractCommand
        {
            IntermediaryId = request.IntermediaryId,
            ContractNumber = request.ContractNumber,
            ContractType = request.ContractType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            FeeType = request.FeeType,
            FeeAmount = request.FeeAmount,
            Description = request.Description
        });

        return CreatedAtAction(
            nameof(GetContractsByIntermediary),
            new { intermediaryId = request.IntermediaryId },
            contractId);
    }
}
