using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Cases.Commands;
using Contentieux.Application.Features.Cases.Dtos;
using Contentieux.Application.Features.Cases.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/cases")]
[Authorize]
public class CasesController : ApiController
{
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<CaseListDto>>> GetCases(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? status = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] int? courtId = null,
        [FromQuery] int? year = null,
        [FromQuery] string? search = null,
        [FromQuery] int? intermediaryId = null)
    {
        var result = await Mediator.Send(new GetCasesQuery
        {
            Page = page,
            PageSize = pageSize,
            Status = status,
            CategoryId = categoryId,
            CourtId = courtId,
            Year = year,
            Search = search,
            IntermediaryId = intermediaryId
        });

        return Ok(result);
    }

    [HttpGet("export")]
    [Authorize(Roles = "admin,responsable,directeur")]
    public async Task<IActionResult> ExportCases(
        [FromQuery] string? status = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] int? courtId = null,
        [FromQuery] int? year = null,
        [FromQuery] string? search = null,
        [FromQuery] int? intermediaryId = null)
    {
        var fileBytes = await Mediator.Send(new ExportCasesQuery
        {
            Status = status,
            CategoryId = categoryId,
            CourtId = courtId,
            Year = year,
            Search = search,
            IntermediaryId = intermediaryId
        });

        return File(
            fileBytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"cases-export-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CaseDetailDto>> GetCaseById(int id)
    {
        var result = await Mediator.Send(new GetCaseByIdQuery { CaseId = id });
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> CreateCase([FromBody] CreateCaseRequest request)
    {
        var caseId = await Mediator.Send(new CreateCaseCommand
        {
            ReferenceNumber = request.ReferenceNumber,
            Title = request.Title,
            Description = request.Description,
            CaseNature = request.CaseNature,
            FilingDate = request.FilingDate,
            CategoryId = request.CategoryId,
            CourtId = request.CourtId,
            OurRole = request.OurRole,
            FinancialStake = request.FinancialStake,
            Notes = request.Notes,
            ParentCaseId = request.ParentCaseId,
            Parties = request.Parties,
            IntermediaryIds = request.IntermediaryIds
        });

        return CreatedAtAction(nameof(GetCaseById), new { id = caseId }, caseId);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<IActionResult> UpdateCase(int id, [FromBody] UpdateCaseRequest request)
    {
        await Mediator.Send(new UpdateCaseCommand
        {
            CaseId = id,
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            CourtId = request.CourtId,
            OurRole = request.OurRole,
            FinancialStake = request.FinancialStake,
            Notes = request.Notes,
            AssignedTo = request.AssignedTo
        });

        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<IActionResult> ChangeCaseStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        await Mediator.Send(new ChangeCaseStatusCommand
        {
            CaseId = id,
            NewStatus = request.NewStatus,
            Reason = request.Reason
        });

        return NoContent();
    }

    [HttpPost("{id:int}/parties")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> AddCaseParty(int id, [FromBody] AddCasePartyRequest request)
    {
        var casePartyId = await Mediator.Send(new AddCasePartyCommand
        {
            CaseId = id,
            PartyId = request.PartyId,
            RoleInCase = request.RoleInCase,
            Notes = request.Notes
        });

        return Ok(casePartyId);
    }

    [HttpDelete("{id:int}/parties/{casePartyId:int}")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<IActionResult> RemoveCaseParty(int id, int casePartyId)
    {
        await Mediator.Send(new RemoveCasePartyCommand
        {
            CaseId = id,
            CasePartyId = casePartyId
        });

        return NoContent();
    }

    [HttpPost("{id:int}/intermediaries")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> AddCaseIntermediary(int id, [FromBody] AddCaseIntermediaryRequest request)
    {
        var caseIntermediaryId = await Mediator.Send(new AddCaseIntermediaryCommand
        {
            CaseId = id,
            IntermediaryId = request.IntermediaryId,
            RoleInCase = request.RoleInCase,
            Notes = request.Notes
        });

        return Ok(caseIntermediaryId);
    }

    [HttpDelete("{id:int}/intermediaries/{caseIntermediaryId:int}")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<IActionResult> RemoveCaseIntermediary(int id, int caseIntermediaryId)
    {
        await Mediator.Send(new RemoveCaseIntermediaryCommand
        {
            CaseId = id,
            CaseIntermediaryId = caseIntermediaryId
        });

        return NoContent();
    }
}
