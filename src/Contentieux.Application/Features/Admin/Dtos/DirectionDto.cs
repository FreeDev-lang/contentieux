namespace Contentieux.Application.Features.Admin.Dtos;

public class DirectionDto
{
    public int DirectionId { get; set; }
    public string DirectionName { get; set; } = string.Empty;
    public string DirectionCode { get; set; } = string.Empty;
    public string? Wilaya { get; set; }
    public bool IsCentral { get; set; }
    public bool IsActive { get; set; }
    public int UserCount { get; set; }
    public int CaseCount { get; set; }
}
