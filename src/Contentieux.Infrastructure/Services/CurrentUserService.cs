using Contentieux.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Contentieux.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int UserId =>
        GetClaimInt(JwtRegisteredClaimNames.Sub) != 0
            ? GetClaimInt(JwtRegisteredClaimNames.Sub)
            : GetClaimInt("UserId");

    public int DirectionId =>
        GetClaimInt("direction_id") != 0
            ? GetClaimInt("direction_id")
            : GetClaimInt("DirectionId");

    public string Role =>
        GetClaimValue(ClaimTypes.Role) ??
        GetClaimValue("role") ??
        GetClaimValue("Role") ??
        string.Empty;

    public bool IsCentralDirection =>
        (bool.TryParse(GetClaimValue("is_central"), out var isCentral) && isCentral) ||
        (bool.TryParse(GetClaimValue("IsCentralDirection"), out var isCentralDirection) && isCentralDirection);

    private string? GetClaimValue(string claimType)
    {
        return _httpContextAccessor.HttpContext?.User.FindFirst(claimType)?.Value;
    }

    private int GetClaimInt(string claimType)
    {
        var value = GetClaimValue(claimType);
        return int.TryParse(value, out var result) ? result : 0;
    }
}
