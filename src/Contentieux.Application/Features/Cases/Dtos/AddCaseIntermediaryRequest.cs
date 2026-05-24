namespace Contentieux.Application.Features.Cases.Dtos;

public class AddCaseIntermediaryRequest
{
    public int IntermediaryId { get; set; }
    public string RoleInCase { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
