using Contentieux.Application.Features.Auth.Dtos;
using Contentieux.Domain.Entities;

namespace Contentieux.Application.Features.Auth;

internal static class AuthMapper
{
    public static UserInfoDto ToUserInfoDto(User user)
    {
        return new UserInfoDto
        {
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.RoleName,
            DirectionId = user.DirectionId,
            DirectionName = user.Direction.DirectionName,
            IsCentralDirection = user.Direction.IsCentral
        };
    }
}
