using Contentieux.Application.Common.Attributes;
using MediatR;

namespace Contentieux.Application.Features.Admin.Commands;

[RequirePermission("admin.users")]
public class UpdateUserCommand : IRequest<Unit>
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public int DirectionId { get; set; }
    public bool IsActive { get; set; }
}
