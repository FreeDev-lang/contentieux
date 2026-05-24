using Contentieux.Domain.Interfaces;

namespace Contentieux.API.Middleware;

public static class TenantFilterMiddleware
{
    public static bool ShouldApplyDirectionFilter(ICurrentUserService currentUserService)
    {
        if (currentUserService.IsCentralDirection)
        {
            return false;
        }

        return !string.Equals(currentUserService.Role, "admin", StringComparison.OrdinalIgnoreCase);
    }

    public static int? GetDirectionFilter(ICurrentUserService currentUserService)
    {
        if (!ShouldApplyDirectionFilter(currentUserService))
        {
            return null;
        }

        return currentUserService.DirectionId;
    }
}
