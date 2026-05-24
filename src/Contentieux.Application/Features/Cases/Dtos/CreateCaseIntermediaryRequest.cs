namespace Contentieux.Application.Features.Cases.Dtos;

public class CreateCaseIntermediaryRequest
{
    public int IntermediaryId { get; set; }
    public string RoleInCase { get; set; } = string.Empty;
}
