namespace Contentieux.Application.Features.Reports.Dtos;

public class FinancialReportDto
{
    public decimal TotalCondemnationsReceived { get; set; }
    public decimal TotalCondemnationsPaid { get; set; }
    public decimal TotalHonoraires { get; set; }
    public List<IntermediaryFinancialDto> ByIntermediary { get; set; } = new();
}
