using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Reports.Queries;

[RequirePermission("reports.export")]
public class ExportReportPdfQuery : IRequest<byte[]>
{
    public string ReportType { get; set; } = "dashboard";
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? DirectionId { get; set; }
    public int? Year { get; set; }
}
