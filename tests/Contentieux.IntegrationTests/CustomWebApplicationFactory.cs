using Contentieux.Infrastructure.Data;
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Contentieux.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Testing");
        Environment.SetEnvironmentVariable("JWT_KEY", "IntegrationTestsJwtSigningKeyMinimum32Chars!");
        Environment.SetEnvironmentVariable("ADMIN_DEFAULT_PASSWORD", "admnMARWpass");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "IntegrationTestsJwtSigningKeyMinimum32Chars!",
                ["Jwt:Issuer"] = "MARW-Contentieux",
                ["Jwt:Audience"] = "MARW-Contentieux-Client",
                ["Database:ApplyMigrationsOnStartup"] = "false",
                ["Database:SeedData"] = "false"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ContentieuxDbContext>>();
            services.RemoveAll<ContentieuxDbContext>();

            services.AddDbContext<ContentieuxDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            var hangfireDescriptors = services
                .Where(d => d.ServiceType.FullName?.StartsWith("Hangfire") == true
                    || d.ImplementationType?.FullName?.StartsWith("Hangfire") == true
                    || d.ServiceType.Namespace?.StartsWith("Hangfire") == true
                    || d.ImplementationType?.Namespace?.StartsWith("Hangfire") == true)
                .ToList();

            foreach (var hangfireDescriptor in hangfireDescriptors)
            {
                services.Remove(hangfireDescriptor);
            }

            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseMemoryStorage());

            services.AddHangfireServer();

            services.RemoveAll<IApplicationFeatureProvider<ControllerFeature>>();
            services.AddSingleton<IApplicationFeatureProvider<ControllerFeature>, ApiOnlyControllerFeatureProvider>();
        });

        builder.UseEnvironment("Testing");
    }
}
