using Contentieux.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Data;

public class ContentieuxDbContext : DbContext
{
    public ContentieuxDbContext(DbContextOptions<ContentieuxDbContext> options)
        : base(options)
    {
    }

    public DbSet<Direction> Directions => Set<Direction>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Court> Courts => Set<Court>();
    public DbSet<CaseCategory> CaseCategories => Set<CaseCategory>();
    public DbSet<Case> Cases => Set<Case>();
    public DbSet<Party> Parties => Set<Party>();
    public DbSet<CaseParty> CaseParties => Set<CaseParty>();
    public DbSet<Intermediary> Intermediaries => Set<Intermediary>();
    public DbSet<CaseIntermediary> CaseIntermediaries => Set<CaseIntermediary>();
    public DbSet<Hearing> Hearings => Set<Hearing>();
    public DbSet<Judgment> Judgments => Set<Judgment>();
    public DbSet<Deadline> Deadlines => Set<Deadline>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Correspondence> Correspondences => Set<Correspondence>();
    public DbSet<LegalServing> LegalServings => Set<LegalServing>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<DeadlineSetting> DeadlineSettings => Set<DeadlineSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContentieuxDbContext).Assembly);
    }
}
