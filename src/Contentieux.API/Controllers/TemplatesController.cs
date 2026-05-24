using Contentieux.Application.Features.Templates.Commands;
using Contentieux.Application.Features.Templates.Dtos;
using Contentieux.Application.Features.Templates.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/templates")]
[Authorize]
public class TemplatesController : ApiController
{
    [HttpGet]
    public async Task<ActionResult<List<TemplateDto>>> GetTemplates([FromQuery] string? category = null)
    {
        var result = await Mediator.Send(new GetTemplatesQuery
        {
            Category = category,
            ActiveOnly = true
        });

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "admin,responsable")]
    public async Task<ActionResult<int>> CreateTemplate([FromBody] CreateTemplateRequest request)
    {
        var templateId = await Mediator.Send(new CreateTemplateCommand
        {
            TemplateName = request.TemplateName,
            TemplateCategory = request.TemplateCategory,
            Content = request.Content,
            Placeholders = request.Placeholders
        });

        return CreatedAtAction(nameof(GetTemplates), new { category = request.TemplateCategory }, templateId);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin,responsable")]
    public async Task<IActionResult> UpdateTemplate(int id, [FromBody] UpdateTemplateRequest request)
    {
        await Mediator.Send(new UpdateTemplateCommand
        {
            TemplateId = id,
            TemplateName = request.TemplateName,
            Content = request.Content,
            Placeholders = request.Placeholders,
            IsActive = request.IsActive
        });

        return NoContent();
    }

    [HttpPost("generate")]
    public async Task<ActionResult<string>> GenerateDocumentFromTemplate([FromBody] GenerateFromTemplateRequest request)
    {
        var result = await Mediator.Send(new GenerateDocumentFromTemplateQuery
        {
            TemplateId = request.TemplateId,
            CaseId = request.CaseId
        });

        return Ok(result);
    }
}
