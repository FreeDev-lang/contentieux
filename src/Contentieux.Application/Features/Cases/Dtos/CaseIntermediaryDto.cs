namespace Contentieux.Application.Features.Cases.Dtos;

public class CaseIntermediaryDto
{
    public int CaseIntermediaryId { get; set; }
    public int IntermediaryId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string IntermediaryType { get; set; } = string.Empty;
    public string RoleInCase { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public DateTime? EndDate { get; set; }
}
