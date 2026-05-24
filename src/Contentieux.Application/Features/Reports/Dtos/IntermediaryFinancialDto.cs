namespace Contentieux.Application.Features.Reports.Dtos;

public class IntermediaryFinancialDto
{
    public int IntermediaryId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string IntermediaryType { get; set; } = string.Empty;
    public decimal TotalInvoiced { get; set; }
    public decimal TotalPaid { get; set; }
    public int CaseCount { get; set; }
    public decimal? WinRate { get; set; }
}
