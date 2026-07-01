using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ContentieuxDbContext context)
    {
        var adminPassword = Environment.GetEnvironmentVariable("ADMIN_DEFAULT_PASSWORD");

        await SeedRolesAsync(context);
        await SeedPermissionsAsync(context);
        await SeedRolePermissionsAsync(context);
        await SeedDeadlineSettingsAsync(context);
        await SeedDirectionAsync(context);
        await SeedAdminUserAsync(context, adminPassword);
        await DemoDataSeeder.SeedAsync(context);
    }

    private static async Task SeedRolesAsync(ContentieuxDbContext context)
    {
        if (await context.Roles.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;
        var roles = new List<Role>
        {
            new() { RoleName = "admin", DisplayName = "Administrateur", Description = "Administrateur système", CreatedAt = now },
            new() { RoleName = "responsable", DisplayName = "Responsable du contentieux", Description = "Responsable du service juridique", CreatedAt = now },
            new() { RoleName = "agent_saisie", DisplayName = "Agent de saisie", Description = "Agent chargé de la saisie", CreatedAt = now },
            new() { RoleName = "directeur", DisplayName = "Directeur", Description = "Directeur MARW", CreatedAt = now }
        };

        await context.Roles.AddRangeAsync(roles);
        await context.SaveChangesAsync();
    }

    private static async Task SeedPermissionsAsync(ContentieuxDbContext context)
    {
        if (await context.Permissions.AnyAsync())
        {
            return;
        }

        var permissions = new List<Permission>
        {
            new() { PermissionCode = "cases.create", Module = "Cases", Description = "Créer une affaire" },
            new() { PermissionCode = "cases.read", Module = "Cases", Description = "Consulter les affaires" },
            new() { PermissionCode = "cases.update", Module = "Cases", Description = "Modifier une affaire" },
            new() { PermissionCode = "cases.delete", Module = "Cases", Description = "Supprimer une affaire" },
            new() { PermissionCode = "documents.create", Module = "Documents", Description = "Ajouter un document" },
            new() { PermissionCode = "documents.read", Module = "Documents", Description = "Consulter les documents" },
            new() { PermissionCode = "documents.delete", Module = "Documents", Description = "Supprimer un document" },
            new() { PermissionCode = "hearings.create", Module = "Hearings", Description = "Créer une audience" },
            new() { PermissionCode = "hearings.update", Module = "Hearings", Description = "Modifier une audience" },
            new() { PermissionCode = "judgments.create", Module = "Judgments", Description = "Enregistrer un jugement" },
            new() { PermissionCode = "invoices.create", Module = "Invoices", Description = "Saisir une facture" },
            new() { PermissionCode = "invoices.validate", Module = "Invoices", Description = "Valider une facture" },
            new() { PermissionCode = "invoices.pay", Module = "Invoices", Description = "Marquer une facture comme payée" },
            new() { PermissionCode = "reports.dashboard", Module = "Reports", Description = "Consulter le tableau de bord" },
            new() { PermissionCode = "reports.read", Module = "Reports", Description = "Consulter les rapports" },
            new() { PermissionCode = "reports.export", Module = "Reports", Description = "Exporter les rapports" },
            new() { PermissionCode = "admin.users", Module = "Admin", Description = "Gérer les utilisateurs" },
            new() { PermissionCode = "admin.settings", Module = "Admin", Description = "Gérer les paramètres" },
            new() { PermissionCode = "admin.audit", Module = "Admin", Description = "Consulter le journal d'audit" }
        };

        await context.Permissions.AddRangeAsync(permissions);
        await context.SaveChangesAsync();
    }

    private static async Task SeedRolePermissionsAsync(ContentieuxDbContext context)
    {
        if (await context.RolePermissions.AnyAsync())
        {
            return;
        }

        var roles = await context.Roles.ToDictionaryAsync(r => r.RoleName, r => r.RoleId);
        var permissions = await context.Permissions.ToDictionaryAsync(p => p.PermissionCode, p => p.PermissionId);

        var rolePermissionMap = new Dictionary<string, string[]>
        {
            ["admin"] =
            [
                "cases.create", "cases.read", "cases.update", "cases.delete",
                "documents.create", "documents.read", "documents.delete",
                "hearings.create", "hearings.update",
                "judgments.create",
                "invoices.create", "invoices.validate", "invoices.pay",
                "reports.dashboard", "reports.read", "reports.export",
                "admin.users", "admin.settings", "admin.audit"
            ],
            ["responsable"] =
            [
                "cases.create", "cases.read", "cases.update",
                "documents.create", "documents.read", "documents.delete",
                "hearings.create", "hearings.update",
                "judgments.create",
                "invoices.create", "invoices.validate", "invoices.pay",
                "reports.dashboard", "reports.read", "reports.export"
            ],
            ["agent_saisie"] =
            [
                "cases.create", "cases.read", "cases.update",
                "documents.create", "documents.read",
                "hearings.create", "hearings.update",
                "judgments.create",
                "invoices.create",
                "reports.dashboard"
            ],
            ["directeur"] =
            [
                "cases.read",
                "reports.dashboard", "reports.read", "reports.export"
            ]
        };

        var rolePermissions = new List<RolePermission>();

        foreach (var (roleName, permissionCodes) in rolePermissionMap)
        {
            foreach (var permissionCode in permissionCodes)
            {
                rolePermissions.Add(new RolePermission
                {
                    RoleId = roles[roleName],
                    PermissionId = permissions[permissionCode]
                });
            }
        }

        await context.RolePermissions.AddRangeAsync(rolePermissions);
        await context.SaveChangesAsync();
    }

    private static async Task SeedDeadlineSettingsAsync(ContentieuxDbContext context)
    {
        if (await context.DeadlineSettings.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;
        var settings = new List<DeadlineSetting>
        {
            new() { DeadlineType = DeadlineType.Appel, DurationDays = 30, AlertDaysBefore = "15,7,3,1", Description = "Délai d'appel", UpdatedAt = now },
            new() { DeadlineType = DeadlineType.Opposition, DurationDays = 10, AlertDaysBefore = "7,3,1", Description = "Délai d'opposition", UpdatedAt = now },
            new() { DeadlineType = DeadlineType.Cassation, DurationDays = 60, AlertDaysBefore = "15,7,3,1", Description = "Délai de cassation", UpdatedAt = now },
            new() { DeadlineType = DeadlineType.Execution, DurationDays = 30, AlertDaysBefore = "15,7,3,1", Description = "Délai d'exécution", UpdatedAt = now }
        };

        await context.DeadlineSettings.AddRangeAsync(settings);
        await context.SaveChangesAsync();
    }

    private static async Task SeedDirectionAsync(ContentieuxDbContext context)
    {
        if (await context.Directions.AnyAsync())
        {
            return;
        }

        var direction = new Direction
        {
            DirectionName = "Direction Centrale MARW",
            DirectionCode = "CENTRAL",
            IsCentral = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Directions.AddAsync(direction);
        await context.SaveChangesAsync();
    }

    private static async Task SeedAdminUserAsync(ContentieuxDbContext context, string? adminPassword)
    {
        if (await context.Users.AnyAsync())
        {
            return;
        }

        var isInMemory = context.Database.ProviderName?.Contains("InMemory", StringComparison.OrdinalIgnoreCase) == true;

        if (isInMemory)
        {
            adminPassword ??= "admnMARWpass";
        }
        else if (string.IsNullOrWhiteSpace(adminPassword))
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
                ?? string.Empty;

            var isDev = string.IsNullOrWhiteSpace(env) || string.Equals(env, "Development", StringComparison.OrdinalIgnoreCase);
            var isTest = string.Equals(env, "Testing", StringComparison.OrdinalIgnoreCase);

            if (!isDev && !isTest)
            {
                throw new InvalidOperationException("ADMIN_DEFAULT_PASSWORD must be set for admin seeding in non-Development environments.");
            }

            adminPassword = "admnMARWpass";
        }

        var adminRoleId = await context.Roles
            .Where(r => r.RoleName == "admin")
            .Select(r => r.RoleId)
            .FirstAsync();

        var centralDirectionId = await context.Directions
            .Where(d => d.DirectionCode == "CENTRAL")
            .Select(d => d.DirectionId)
            .FirstAsync();

        var now = DateTime.UtcNow;

        var adminUser = new User
        {
            Username = "admin",
            Email = "admin@marw.gov.dz",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
            FullName = "Administrateur Système",
            RoleId = adminRoleId,
            DirectionId = centralDirectionId,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        await context.Users.AddAsync(adminUser);
        await context.SaveChangesAsync();
    }
}
