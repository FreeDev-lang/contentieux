namespace Contentieux.Application.Features.Reports.Dtos;

public class CaseStatsDto
{
    public int TotalCases { get; set; }
    public List<ChartDataPoint> ByStatus { get; set; } = new();
    public List<ChartDataPoint> ByCategory { get; set; } = new();
    public List<ChartDataPoint> ByYear { get; set; } = new();
    public List<ChartDataPoint> ByDirection { get; set; } = new();
}
