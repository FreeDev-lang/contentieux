using Contentieux.Application.Features.Documents.Commands;
using Contentieux.Application.Features.Documents.Dtos;
using Contentieux.Application.Features.Documents.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1")]
[Authorize]
public class DocumentsController : ApiController
{
    [HttpGet("cases/{caseId:int}/documents")]
    public async Task<ActionResult<List<DocumentDto>>> GetDocumentsByCase(int caseId)
    {
        var result = await Mediator.Send(new GetDocumentsByCaseQuery { CaseId = caseId });
        return Ok(result);
    }

    [HttpPost("cases/{caseId:int}/documents")]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> UploadDocument(
        int caseId,
        [FromForm] IFormFile file,
        [FromForm] string documentType,
        [FromForm] string? description)
    {
        if (file is null)
        {
            return BadRequest(new { success = false, message = "File is required." });
        }

        await using var stream = file.OpenReadStream();

        var documentId = await Mediator.Send(new UploadDocumentCommand
        {
            CaseId = caseId,
            FileName = file.FileName,
            FileStream = stream,
            ContentType = file.ContentType,
            FileSize = file.Length,
            DocumentType = documentType,
            Description = description
        });

        return CreatedAtAction(nameof(GetDocumentsByCase), new { caseId }, documentId);
    }

    [HttpGet("documents/{id:int}/download")]
    public async Task<IActionResult> DownloadDocument(int id)
    {
        var (stream, fileName, contentType) = await Mediator.Send(new DownloadDocumentQuery { DocumentId = id });
        return File(stream, contentType, fileName);
    }

    [HttpDelete("documents/{id:int}")]
    [Authorize(Roles = "admin,responsable")]
    public async Task<IActionResult> DeleteDocument(int id)
    {
        await Mediator.Send(new DeleteDocumentCommand { DocumentId = id });
        return NoContent();
    }
}
