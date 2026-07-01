using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Contentieux.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly ContentieuxDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditService(
        ContentieuxDbContext context,
        ICurrentUserService currentUserService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _currentUserService = currentUserService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(
        AuditAction action,
        string entityType,
        int entityId,
        string? description = null,
        object? oldValues = null,
        object? newValues = null,
        bool saveImmediately = false)
    {
        // The current principal is anonymous during login (the token is issued
        // in that same request), so _currentUserService.UserId is 0. Fall back
        // to the User entity being acted upon (login audits pass the user id as
        // entityId). Never persist an audit row with an invalid actor (0), which
        // would violate the users foreign key.
        var actorId = _currentUserService.UserId;
        if (actorId == 0 && entityType == nameof(User))
        {
            actorId = entityId;
        }
        if (actorId == 0)
        {
            return;
        }

        var log = new ActivityLog
        {
            UserId = actorId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Description = description,
            OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
            NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
            IpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString(),
            UserAgent = _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"].ToString(),
            CreatedAt = DateTime.UtcNow
        };

        _context.ActivityLogs.Add(log);

        if (saveImmediately)
        {
            await _context.SaveChangesAsync();
        }
    }
}
