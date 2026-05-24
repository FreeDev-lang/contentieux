using Contentieux.Domain.Interfaces;

namespace Contentieux.Application.Common;

public static class TenantAccess
{
    public static bool ShouldApplyDirectionFilter(ICurrentUserService currentUserService)
    {
        if (currentUserService.IsCentralDirection)
        {
            return false;
        }

        return !string.Equals(currentUserService.Role, "admin", StringComparison.OrdinalIgnoreCase);
    }

    public static int? GetDirectionFilter(ICurrentUserService currentUserService, int? requestedDirectionId)
    {
        if (ShouldApplyDirectionFilter(currentUserService))
        {
            return currentUserService.DirectionId;
        }

        return requestedDirectionId;
    }

    public static void EnsureCanAccessCase(ICurrentUserService currentUserService, int caseDirectionId)
    {
        if (!ShouldApplyDirectionFilter(currentUserService))
        {
            return;
        }

        if (currentUserService.DirectionId != caseDirectionId)
        {
            throw new Exceptions.ForbiddenException("Access to this case is forbidden.");
        }
    }
}
