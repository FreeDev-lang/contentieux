namespace Contentieux.Application.Features.Auth.Dtos;

public class UserInfoDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int DirectionId { get; set; }
    public string DirectionName { get; set; } = string.Empty;
    public bool IsCentralDirection { get; set; }
}
