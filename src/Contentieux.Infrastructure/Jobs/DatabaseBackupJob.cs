using System.Diagnostics;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Contentieux.Infrastructure.Jobs;

public class DatabaseBackupJob
{
    private readonly IConfiguration _configuration;
    private readonly INotificationService _notificationService;
    private readonly ContentieuxDbContext _context;
    private readonly ILogger<DatabaseBackupJob> _logger;

    public DatabaseBackupJob(
        IConfiguration configuration,
        INotificationService notificationService,
        ContentieuxDbContext context,
        ILogger<DatabaseBackupJob> logger)
    {
        _configuration = configuration;
        _notificationService = notificationService;
        _context = context;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        try
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            var backupPath = _configuration["DatabaseBackup:BackupPath"] ?? "./backups/";
            var pgDumpPath = _configuration["DatabaseBackup:PgDumpPath"] ?? "pg_dump";

            Directory.CreateDirectory(backupPath);

            var connectionBuilder = new NpgsqlConnectionStringBuilder(connectionString);
            var localBackupPath = Path.Combine(backupPath, $"contentieux-backup-{DateTime.UtcNow:yyyyMMddHHmmss}.sql");

            var arguments =
                $"-h {connectionBuilder.Host} -p {connectionBuilder.Port} -U {connectionBuilder.Username} -d {connectionBuilder.Database} -F p -f \"{localBackupPath}\"";

            var processStartInfo = new ProcessStartInfo
            {
                FileName = pgDumpPath,
                Arguments = arguments,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            processStartInfo.Environment["PGPASSWORD"] = connectionBuilder.Password;

            using var process = Process.Start(processStartInfo);

            if (process is null)
            {
                throw new InvalidOperationException("Failed to start pg_dump process.");
            }

            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                var error = process.StandardError.ReadToEnd();
                throw new InvalidOperationException($"pg_dump failed with exit code {process.ExitCode}: {error}");
            }

            var remotePath = _configuration.GetValue<string>("DatabaseBackup:RemotePath");
            if (!string.IsNullOrEmpty(remotePath))
            {
                try
                {
                    if (!Directory.Exists(remotePath))
                        Directory.CreateDirectory(remotePath);

                    var remoteFilePath = Path.Combine(remotePath, Path.GetFileName(localBackupPath));
                    File.Copy(localBackupPath, remoteFilePath, overwrite: true);
                    _logger.LogInformation("Backup copied to remote path: {RemotePath}", remoteFilePath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to copy backup to remote path: {RemotePath}", remotePath);
                    await NotifyAdminOfFailure($"Backup remote copy failed: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database backup failed");
            await NotifyAdminOfFailure($"Backup failed: {ex.Message}");
        }
    }

    private async Task NotifyAdminOfFailure(string message)
    {
        var adminUsers = await _context.Users
            .Where(u => u.Role.RoleName == "admin" && u.IsActive)
            .Select(u => u.UserId)
            .ToListAsync();

        foreach (var adminId in adminUsers)
        {
            var notification = new Notification
            {
                UserId = adminId,
                NotificationType = NotificationType.System,
                Title = "Backup Failure",
                Message = message,
                Severity = NotificationSeverity.Critical,
                CreatedAt = DateTime.UtcNow
            };
            _context.Notifications.Add(notification);
        }

        await _context.SaveChangesAsync();
    }
}
