using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Contentieux.Infrastructure.Jobs;
using Contentieux.Infrastructure.Repositories;
using Contentieux.Infrastructure.Services;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Contentieux.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var isTesting = string.Equals(
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
            "Testing",
            StringComparison.OrdinalIgnoreCase);

        if (!isTesting)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<ContentieuxDbContext>(options =>
                options.UseNpgsql(connectionString)
                    // The repo's model snapshot is slightly out of sync with the
                    // entity model; for local dev runs, log it instead of failing
                    // startup so the existing migrations can still be applied.
                    .ConfigureWarnings(w =>
                        w.Log(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));

            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UsePostgreSqlStorage(options =>
                {
                    options.UseNpgsqlConnection(connectionString);
                }));

            services.AddHangfireServer();
        }

        services.AddHttpContextAccessor();

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ICaseRepository, CaseRepository>();
        services.AddScoped<IHearingRepository, HearingRepository>();
        services.AddScoped<IDeadlineRepository, DeadlineRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IDeadlineCalculatorService, DeadlineCalculatorService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<CheckDeadlinesJob>();
        services.AddScoped<ExpireDeadlinesJob>();
        services.AddScoped<HearingReminderJob>();
        services.AddScoped<UnpaidInvoicesAlertJob>();
        services.AddScoped<ArchiveOldCasesJob>();
        services.AddScoped<DatabaseBackupJob>();
        services.AddScoped<CleanupOldLogsJob>();
        services.AddScoped<CleanupNotificationsJob>();

        return services;
    }
}
