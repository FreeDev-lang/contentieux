namespace Contentieux.Application.Features.Admin.Dtos;

public class UpdateUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public int DirectionId { get; set; }
    public bool IsActive { get; set; }
}
