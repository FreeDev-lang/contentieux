namespace Contentieux.Application.Features.ReferenceData.Dtos;

public class CourtLookupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}
