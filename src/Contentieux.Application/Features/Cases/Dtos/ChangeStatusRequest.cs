namespace Contentieux.Application.Features.Cases.Dtos;

public class ChangeStatusRequest
{
    public string NewStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
}
