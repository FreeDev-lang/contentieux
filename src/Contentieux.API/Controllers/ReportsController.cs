using Contentieux.Application.Features.Reports.Dtos;
using Contentieux.Application.Features.Reports.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/reports")]
[Authorize]
public class ReportsController : ApiController
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> GetDashboard()
    {
        var result = await Mediator.Send(new GetDashboardQuery());
        return Ok(result);
    }

    [HttpGet("cases-stats")]
    [Authorize(Roles = "admin,responsable,directeur")]
    public async Task<ActionResult<CaseStatsDto>> GetCaseStats(
        [FromQuery] int? year = null,
        [FromQuery] int? directionId = null)
    {
        var result = await Mediator.Send(new GetCaseStatsQuery
        {
            Year = year,
            DirectionId = directionId
        });

        return Ok(result);
    }

    [HttpGet("financial")]
    [Authorize(Roles = "admin,responsable,directeur")]
    public async Task<ActionResult<FinancialReportDto>> GetFinancialReport(
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null,
        [FromQuery] int? directionId = null)
    {
        var result = await Mediator.Send(new GetFinancialReportQuery
        {
            DateFrom = dateFrom,
            DateTo = dateTo,
            DirectionId = directionId
        });

        return Ok(result);
    }

    [HttpGet("export/pdf")]
    [Authorize(Roles = "admin,responsable,directeur")]
    public async Task<IActionResult> ExportReportPdf(
        [FromQuery] string reportType = "dashboard",
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null,
        [FromQuery] int? directionId = null,
        [FromQuery] int? year = null)
    {
        var fileBytes = await Mediator.Send(new ExportReportPdfQuery
        {
            ReportType = reportType,
            DateFrom = dateFrom,
            DateTo = dateTo,
            DirectionId = directionId,
            Year = year
        });

        return File(
            fileBytes,
            "application/pdf",
            $"rapport-{reportType}-{DateTime.UtcNow:yyyyMMdd}.pdf");
    }
}
