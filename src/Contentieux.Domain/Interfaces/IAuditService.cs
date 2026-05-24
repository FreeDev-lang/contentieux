using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Interfaces;

public interface IAuditService
{
    Task LogAsync(
        AuditAction action,
        string entityType,
        int entityId,
        string? description = null,
        object? oldValues = null,
        object? newValues = null,
        bool saveImmediately = false);
}
