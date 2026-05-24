namespace Contentieux.Application.Features.ReferenceData.Dtos;

public class DirectionLookupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Wilaya { get; set; }
}
