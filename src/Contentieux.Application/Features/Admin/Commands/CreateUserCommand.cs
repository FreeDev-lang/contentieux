using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Admin.Commands;

[RequirePermission("admin.users")]
public class CreateUserCommand : IRequest<int>
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public int DirectionId { get; set; }
}
