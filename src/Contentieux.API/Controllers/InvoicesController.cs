using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Invoices.Commands;
using Contentieux.Application.Features.Invoices.Dtos;
using Contentieux.Application.Features.Invoices.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/invoices")]
[Authorize]
public class InvoicesController : ApiController
{
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<InvoiceDto>>> GetInvoices(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? status = null,
        [FromQuery] int? intermediaryId = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null)
    {
        var result = await Mediator.Send(new GetInvoicesQuery
        {
            Page = page,
            PageSize = pageSize,
            Status = status,
            IntermediaryId = intermediaryId,
            DateFrom = dateFrom,
            DateTo = dateTo
        });

        return Ok(result);
    }

    [HttpGet("case/{caseId:int}")]
    public async Task<ActionResult<List<InvoiceDto>>> GetInvoicesByCase(int caseId)
    {
        var result = await Mediator.Send(new GetInvoicesByCaseQuery { CaseId = caseId });
        return Ok(result);
    }

    [HttpGet("summary")]
    public async Task<ActionResult<InvoiceSummaryDto>> GetInvoiceSummary(
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null)
    {
        var result = await Mediator.Send(new GetInvoiceSummaryQuery
        {
            DateFrom = dateFrom,
            DateTo = dateTo
        });

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "admin,responsable,agent_saisie")]
    public async Task<ActionResult<int>> CreateInvoice(
        [FromForm] CreateInvoiceRequest request,
        [FromForm] IFormFile? scanFile)
    {
        Stream? fileStream = null;

        if (scanFile is not null)
        {
            fileStream = scanFile.OpenReadStream();
        }

        try
        {
            var invoiceId = await Mediator.Send(new CreateInvoiceCommand
            {
                InvoiceNumber = request.InvoiceNumber,
                CaseId = request.CaseId,
                IntermediaryId = request.IntermediaryId,
                InvoiceDate = request.InvoiceDate,
                AmountHt = request.AmountHt,
                TaxAmount = request.TaxAmount,
                AmountTtc = request.AmountTtc,
                InvoiceType = request.InvoiceType,
                Description = request.Description,
                FileStream = fileStream,
                FileName = scanFile?.FileName,
                ContentType = scanFile?.ContentType,
                FileSize = scanFile?.Length
            });

            return CreatedAtAction(nameof(GetInvoicesByCase), new { caseId = request.CaseId }, invoiceId);
        }
        finally
        {
            if (fileStream is not null)
            {
                await fileStream.DisposeAsync();
            }
        }
    }

    [HttpPatch("{id:int}/validate")]
    [Authorize(Roles = "admin,responsable")]
    public async Task<IActionResult> ValidateInvoice(int id)
    {
        await Mediator.Send(new ValidateInvoiceCommand { InvoiceId = id });
        return NoContent();
    }

    [HttpPatch("{id:int}/reject")]
    [Authorize(Roles = "admin,responsable")]
    public async Task<IActionResult> RejectInvoice(int id, [FromBody] RejectInvoiceBody body)
    {
        await Mediator.Send(new RejectInvoiceCommand
        {
            InvoiceId = id,
            RejectionReason = body.RejectionReason
        });

        return NoContent();
    }

    [HttpPatch("{id:int}/pay")]
    [Authorize(Roles = "admin,responsable")]
    public async Task<IActionResult> MarkInvoicePaid(int id, [FromBody] MarkInvoicePaidBody body)
    {
        await Mediator.Send(new MarkInvoicePaidCommand
        {
            InvoiceId = id,
            PaidAt = body.PaidAt,
            PaymentReference = body.PaymentReference
        });

        return NoContent();
    }
}

public class RejectInvoiceBody
{
    public string RejectionReason { get; set; } = string.Empty;
}

public class MarkInvoicePaidBody
{
    public DateTime PaidAt { get; set; }
    public string PaymentReference { get; set; } = string.Empty;
}
