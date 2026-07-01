using Contentieux.API.Middleware;
using Contentieux.Application;
using Contentieux.Infrastructure;
using Contentieux.Infrastructure.Data;
using Contentieux.Infrastructure.Jobs;
using Hangfire;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System.Text;

// Accept DateTime values of any Kind when writing to timestamptz columns.
// Date-only inputs from the client (filing dates, payment dates, calendar
// bounds) bind as Kind=Unspecified, which Npgsql otherwise rejects. This is a
// pragmatic, app-wide guard for those inputs.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var isTesting = string.Equals(
    Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
    "Testing",
    StringComparison.OrdinalIgnoreCase);

if (!isTesting)
{
    Log.Logger = new LoggerConfiguration()
        .WriteTo.Console()
        .CreateBootstrapLogger();
}

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Configuration.AddEnvironmentVariables();

    var envConnectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");
    if (!string.IsNullOrEmpty(envConnectionString))
        builder.Configuration["ConnectionStrings:DefaultConnection"] = envConnectionString;

    var envJwtKey = Environment.GetEnvironmentVariable("JWT_KEY");
    if (!string.IsNullOrEmpty(envJwtKey))
        builder.Configuration["Jwt:Key"] = envJwtKey;

    var envCorsOrigins = Environment.GetEnvironmentVariable("CORS_ORIGINS");
    if (!string.IsNullOrEmpty(envCorsOrigins))
        builder.Configuration["Cors:AllowedOrigins:0"] = envCorsOrigins;

    if (!builder.Environment.IsEnvironment("Testing"))
    {
        builder.Host.UseSerilog((context, services, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration));
    }

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    builder.Services.AddHttpContextAccessor();

    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? new[] { "http://localhost:3000" };

    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
    });

    builder.Services.AddHsts(options =>
    {
        options.MaxAge = TimeSpan.FromSeconds(builder.Configuration.GetValue("Hsts:MaxAge", 31536000));
        options.IncludeSubDomains = builder.Configuration.GetValue("Hsts:IncludeSubDomains", true);
        options.Preload = builder.Configuration.GetValue("Hsts:Preload", true);
    });

    var jwtKey = builder.Configuration["Jwt:Key"]
        ?? throw new InvalidOperationException("Jwt:Key is not configured.");
    var jwtIssuer = builder.Configuration["Jwt:Issuer"]
        ?? throw new InvalidOperationException("Jwt:Issuer is not configured.");
    var jwtAudience = builder.Configuration["Jwt:Audience"]
        ?? throw new InvalidOperationException("Jwt:Audience is not configured.");

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

    builder.Services.AddAuthorization();
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.DictionaryKeyPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter(System.Text.Json.JsonNamingPolicy.CamelCase));
            options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });

    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = 429;
        options.AddFixedWindowLimiter("login", opt =>
        {
            opt.PermitLimit = 5;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueLimit = 0;
        });
        options.AddFixedWindowLimiter("general", opt =>
        {
            opt.PermitLimit = 100;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueLimit = 10;
        });
    });

    if (builder.Environment.IsEnvironment("Testing"))
    {
        builder.Services.AddHealthChecks();
    }
    else
    {
        builder.Services.AddHealthChecks()
            .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!,
                name: "postgresql",
                tags: new[] { "db", "ready" });
    }

    if (!builder.Environment.IsEnvironment("Testing"))
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "MARW Contentieux API",
                Version = "v1"
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
            });
        });
    }

    builder.Services.AddSingleton<HangfireAuthorizationFilter>();

    var app = builder.Build();

    if (!app.Environment.IsDevelopment())
    {
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseExceptionHandlingMiddleware();

    if (!app.Environment.IsEnvironment("Testing"))
    {
        app.UseSerilogRequestLogging();
    }

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseRateLimiter();

    app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
                DictionaryKeyPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            };
            var result = System.Text.Json.JsonSerializer.Serialize(new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(e => new
                {
                    name = e.Key,
                    status = e.Value.Status.ToString(),
                    duration = e.Value.Duration.TotalMilliseconds
                }),
                totalDuration = report.TotalDuration.TotalMilliseconds
            }, jsonOptions);
            await context.Response.WriteAsync(result);
        }
    }).AllowAnonymous();

    app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = _ => false
    }).AllowAnonymous();

    app.MapControllers();

    app.MapHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { app.Services.GetRequiredService<HangfireAuthorizationFilter>() }
    });

    using (var scope = app.Services.CreateScope())
    {
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var applyMigrations = config.GetValue<bool>("Database:ApplyMigrationsOnStartup", false);
        var seedData = config.GetValue<bool>("Database:SeedData", false);
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        if (applyMigrations || env.IsDevelopment())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ContentieuxDbContext>();
            await dbContext.Database.MigrateAsync();
        }

        if (seedData || env.IsDevelopment())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ContentieuxDbContext>();
            await DataSeeder.SeedAsync(dbContext);
        }

        if (env.IsEnvironment("Testing"))
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ContentieuxDbContext>();
            await dbContext.Database.EnsureCreatedAsync();
            await DataSeeder.SeedAsync(dbContext);
        }

        if (!env.IsEnvironment("Testing"))
        {
            RecurringJob.AddOrUpdate<CheckDeadlinesJob>("check-deadlines", job => job.ExecuteAsync(), Cron.Daily(8));
            RecurringJob.AddOrUpdate<ExpireDeadlinesJob>("expire-deadlines", job => job.ExecuteAsync(), Cron.Daily(0, 5));
            RecurringJob.AddOrUpdate<HearingReminderJob>("hearing-reminders", job => job.ExecuteAsync(), Cron.Daily(8));
            RecurringJob.AddOrUpdate<UnpaidInvoicesAlertJob>("unpaid-invoices-alert", job => job.ExecuteAsync(), Cron.Weekly(DayOfWeek.Monday, 9));
            RecurringJob.AddOrUpdate<ArchiveOldCasesJob>("archive-old-cases", job => job.ExecuteAsync(), Cron.Monthly(1, 1));
            RecurringJob.AddOrUpdate<DatabaseBackupJob>("database-backup", job => job.ExecuteAsync(), Cron.Daily(2));
            RecurringJob.AddOrUpdate<CleanupOldLogsJob>("cleanup-old-logs", job => job.ExecuteAsync(), Cron.Monthly(1, 5));
            RecurringJob.AddOrUpdate<CleanupNotificationsJob>(
                "cleanup-notifications",
                job => job.ExecuteAsync(),
                "0 5 1 * *");
        }
    }

    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Application terminated unexpectedly.");
    throw;
}
finally
{
    if (!isTesting)
    {
        Log.CloseAndFlush();
    }
}
