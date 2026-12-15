using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Common;
using AbhiRam.ERP.Domain.Finance;
using AbhiRam.ERP.Domain.Platform;
using AbhiRam.ERP.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;

namespace AbhiRam.ERP.Infrastructure.Persistence;

public class ErpDbContext(DbContextOptions<ErpDbContext> options, ICurrentUser currentUser, IClock clock)
    : IdentityDbContext<ApplicationUser>(options), IAppDbContext
{
    /// <summary>Company the current request may see; -1 hides every company-owned row.</summary>
    public long CompanyFilter => currentUser.CompanyId ?? -1;

    /// <summary>Set by background jobs and setup that legitimately work across the tenant filter.</summary>
    public long? CompanyOverride { get; set; }
    private long EffectiveCompany => CompanyOverride ?? CompanyFilter;

    public static readonly Assembly DomainAssembly = typeof(Entity).Assembly;

    public static IEnumerable<Type> EntityTypes() => DomainAssembly.GetTypes()
        .Where(t => t is { IsClass: true, IsAbstract: false } && (typeof(Entity).IsAssignableFrom(t) || t == typeof(RolePermission)));

    private static readonly Dictionary<string, string> SchemaByType = new()
    {
        ["AuditLog"] = "Audit", ["DataAccessLog"] = "Audit", ["LoginHistory"] = "Audit", ["Notification"] = "Notifications", ["EmailOutbox"] = "Notifications",
        ["NumberSequence"] = "Platform", ["RolePermission"] = "Identity",
        ["Product"] = "Products", ["RoadmapItem"] = "Products", ["Release"] = "Products", ["ProductFeedback"] = "Products", ["ProductDemo"] = "Products",
        ["JobOpening"] = "Recruitment", ["Candidate"] = "Recruitment", ["Interview"] = "Recruitment", ["Offer"] = "Recruitment", ["OfferLetter"] = "Recruitment", ["OfferLetterLine"] = "Recruitment",
        ["AttendanceDay"] = "Attendance", ["LeaveType"] = "Attendance", ["LeaveRequest"] = "Attendance",
        ["ExpenseClaim"] = "Expenses", ["ExpenseCategory"] = "Expenses", ["Campaign"] = "Marketing", ["ContentItem"] = "Marketing",
    };

    public static string SchemaFor(Type t) => SchemaByType.TryGetValue(t.Name, out var s) ? s : t.Namespace!.Split('.').Last() switch { "Crm" => "CRM", var x => x };

    protected override void ConfigureConventions(ModelConfigurationBuilder b)
    {
        b.Properties<decimal>().HavePrecision(19, 4);
        b.Properties<decimal?>().HavePrecision(19, 4);
        b.Properties<string>().HaveMaxLength(450);
        b.Properties<DateTime>().HavePrecision(3);
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);
        mb.Entity<ApplicationUser>().ToTable("Users", "Identity");
        mb.Entity<IdentityRole>().ToTable("Roles", "Identity");
        mb.Entity<IdentityUserRole<string>>().ToTable("UserRoles", "Identity");
        mb.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", "Identity");
        mb.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", "Identity");
        mb.Entity<IdentityUserToken<string>>().ToTable("UserTokens", "Identity");
        mb.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", "Identity");

        foreach (var type in EntityTypes())
        {
            var e = mb.Entity(type);
            e.ToTable(type.Name switch { "Company" => "Companies", "Policy" => "Policies", "Activity" => "Activities", "LoginHistory" => "LoginHistory", "AuditLog" => "AuditLogs", "EmailOutbox" => "EmailOutbox", var n => n + "s" }, SchemaFor(type));
            if (typeof(ICompanyOwned).IsAssignableFrom(type)) e.HasIndex(nameof(ICompanyOwned.CompanyId));
            foreach (var p in type.GetProperties())
            {
                var multiline = p.GetCustomAttribute<MultilineAttribute>() is not null;
                var len = p.GetCustomAttribute<System.ComponentModel.DataAnnotations.StringLengthAttribute>()?.MaximumLength;
                if (p.PropertyType == typeof(string) && p.CanWrite && (multiline || len > 4000)) e.Property(p.Name).HasColumnType("nvarchar(max)");
                if (p.GetCustomAttribute<LookupAttribute>() is { } lk)
                    e.HasOne(lk.Target).WithMany().HasForeignKey(p.Name).OnDelete(DeleteBehavior.Restrict);
            }
            if (typeof(ICompanyOwned).IsAssignableFrom(type) && typeof(ISoftDelete).IsAssignableFrom(type))
                e.HasQueryFilter(BuildFilter(type));
        }

        mb.Entity<RolePermission>().HasKey(x => new { x.RoleId, x.Permission });
        mb.Entity<RolePermission>().HasOne<IdentityRole>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<AuditLog>().HasIndex(x => new { x.EntityType, x.EntityId, x.AtUtc });
        mb.Entity<AuditLog>().HasIndex(x => new { x.UserId, x.AtUtc });
        mb.Entity<AuditLog>().Property(x => x.OldValues).HasColumnType("nvarchar(max)");
        mb.Entity<AuditLog>().Property(x => x.NewValues).HasColumnType("nvarchar(max)");
        mb.Entity<EmailOutbox>().Property(x => x.Body).HasColumnType("nvarchar(max)");
        mb.Entity<LoginHistory>().HasIndex(x => new { x.UserId, x.AtUtc });
        mb.Entity<Notification>().HasIndex(x => new { x.UserId, x.IsRead });
        mb.Entity<NumberSequence>().HasIndex(x => new { x.CompanyId, x.Prefix, x.Year }).IsUnique();

        mb.Entity<Domain.HR.Employee>().HasIndex(x => new { x.CompanyId, x.EmployeeCode }).IsUnique();
        mb.Entity<Domain.Projects.Project>().HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
        mb.Entity<Domain.Projects.WorkItem>().HasIndex(x => new { x.CompanyId, x.Key }).IsUnique();
        mb.Entity<Domain.Projects.WorkItem>().HasIndex(x => new { x.ProjectId, x.Status });
        mb.Entity<Domain.Projects.WorkItem>().HasIndex(x => new { x.AssigneeId, x.Status });
        mb.Entity<Domain.Projects.ProjectMember>().HasIndex(x => new { x.ProjectId, x.EmployeeId }).IsUnique().HasFilter("[IsDeleted] = 0");
        mb.Entity<Domain.Projects.TimesheetWeek>().HasIndex(x => new { x.EmployeeId, x.WeekStart }).IsUnique();
        mb.Entity<Domain.Projects.TimesheetEntry>().HasIndex(x => new { x.EmployeeId, x.Date });
        mb.Entity<Domain.HR.AttendanceDay>().HasIndex(x => new { x.EmployeeId, x.Date }).IsUnique();
        mb.Entity<Domain.Payroll.PayrollRun>().HasIndex(x => new { x.CompanyId, x.Month }).IsUnique().HasFilter("[IsDeleted] = 0");
        mb.Entity<ExchangeRate>().HasIndex(x => new { x.CompanyId, x.FromCurrency, x.ToCurrency, x.RateDate }).IsUnique();
        mb.Entity<JournalEntry>().HasIndex(x => new { x.CompanyId, x.EntryDate });
        mb.Entity<JournalLine>().HasIndex(x => new { x.LedgerAccountId });
        mb.Entity<LedgerAccount>().HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");

        foreach (var fk in mb.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()).Where(fk => !fk.IsOwnership && fk.DeclaringEntityType.ClrType.Namespace?.StartsWith("AbhiRam") == true))
            if (fk.PrincipalEntityType.ClrType != typeof(Microsoft.AspNetCore.Identity.IdentityRole)) fk.DeleteBehavior = DeleteBehavior.Restrict;
    }

    private LambdaExpression BuildFilter(Type type)
    {
        var p = Expression.Parameter(type, "e");
        var notDeleted = Expression.Not(Expression.Property(p, nameof(ISoftDelete.IsDeleted)));
        var company = Expression.Equal(Expression.Property(p, nameof(ICompanyOwned.CompanyId)), Expression.Property(Expression.Constant(this), nameof(EffectiveCompany)));
        return Expression.Lambda(Expression.AndAlso(notDeleted, company), p);
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default)
        => Database.CurrentTransaction is null ? Database.BeginTransactionAsync(ct) : Task.FromResult<IDbContextTransaction>(new NoopTransaction());

    private sealed class NoopTransaction : IDbContextTransaction
    {
        public Guid TransactionId { get; } = Guid.NewGuid();
        public void Commit() { } public Task CommitAsync(CancellationToken ct = default) => Task.CompletedTask;
        public void Rollback() { } public Task RollbackAsync(CancellationToken ct = default) => Task.CompletedTask;
        public void Dispose() { } public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    // ---------------- Audit, tenancy, soft delete, posted-record protection ----------------

    private static readonly HashSet<string> PostedEditable = ["AmountReceived", "AmountPaid", "ReimbursedOn", "IsReconciled", "ModifiedBy", "ModifiedAtUtc", "RowVersion", "ReversedById"];

    public override int SaveChanges(bool acceptAllChangesOnSuccess) => SaveChangesAsync(acceptAllChangesOnSuccess).GetAwaiter().GetResult();

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
    {
        var now = clock.UtcNow;
        var who = currentUser.UserId ?? "system";
        var audits = new List<(EntityEntry Entry, AuditLog Log)>();
        foreach (var entry in ChangeTracker.Entries().Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToList())
        {
            if (entry.Entity is AuditLog or DataAccessLog or LoginHistory or Notification or EmailOutbox) continue;
            Protect(entry);
            if (entry.Entity is AuditableEntity a)
            {
                if (entry.State == EntityState.Added) { a.CreatedBy = who; a.CreatedAtUtc = now; }
                else if (entry.State == EntityState.Modified) { a.ModifiedBy = who; a.ModifiedAtUtc = now; entry.Property(nameof(a.CreatedBy)).IsModified = false; entry.Property(nameof(a.CreatedAtUtc)).IsModified = false; }
            }
            if (entry.Entity is ICompanyOwned owned && entry.State == EntityState.Added && owned.CompanyId == 0)
                owned.CompanyId = EffectiveCompany > 0 ? EffectiveCompany : throw new BusinessRuleException("No company is set up yet.");
            if (entry.Entity is ISoftDelete sd && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                sd.IsDeleted = true; sd.DeletedAtUtc = now; sd.DeletedBy = who;
            }
            audits.Add((entry, new AuditLog
            {
                CompanyId = (entry.Entity as ICompanyOwned)?.CompanyId ?? (entry.Entity as Domain.Organization.Company)?.Id ?? currentUser.CompanyId,
                UserId = currentUser.UserId, UserName = currentUser.UserName, AtUtc = now, EntityType = entry.Metadata.ClrType.Name,
                Action = entry.State switch { EntityState.Added => "Insert", EntityState.Deleted => "Delete", _ => entry.Entity is ISoftDelete { IsDeleted: true } && entry.Property("IsDeleted").IsModified ? "SoftDelete" : "Update" },
                OldValues = entry.State == EntityState.Added ? null : Serialize(entry, original: true),
                NewValues = entry.State == EntityState.Deleted ? null : Serialize(entry, original: false),
            }));
        }
        var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
        if (audits.Count > 0)
        {
            foreach (var (entry, log) in audits)
            {
                log.EntityId = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString() ?? "";
                if (entry.Entity is ICompanyOwned o) log.CompanyId = o.CompanyId;
                AuditLogs.Add(log);
            }
            await base.SaveChangesAsync(true, ct);
        }
        return result;
    }

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    private void Protect(EntityEntry entry)
    {
        switch (entry.Entity)
        {
            case JournalLine line when entry.State is EntityState.Modified or EntityState.Deleted:
                var parent = Set<JournalEntry>().Local.FirstOrDefault(j => j.Id == line.JournalEntryId) ?? Set<JournalEntry>().IgnoreQueryFilters().AsNoTracking().FirstOrDefault(j => j.Id == line.JournalEntryId);
                if (parent?.Status == JournalStatus.Posted) throw new BusinessRuleException("Posted journal lines cannot be changed. Reverse the entry instead.");
                break;
            case JournalEntry when entry.State == EntityState.Deleted && (JournalStatus)entry.OriginalValues[nameof(JournalEntry.Status)]! == JournalStatus.Posted:
                throw new BusinessRuleException("Posted journal entries cannot be deleted. Reverse the entry instead.");
            case JournalEntry when entry.State == EntityState.Modified && (JournalStatus)entry.OriginalValues[nameof(JournalEntry.Status)]! == JournalStatus.Posted:
            case IPostable when entry.State == EntityState.Modified && WasPosted(entry):
                var bad = entry.Properties.Where(p => p.IsModified && !PostedEditable.Contains(p.Metadata.Name) && !Equals(p.OriginalValue, p.CurrentValue)).Select(p => p.Metadata.Name).ToList();
                if (bad.Count > 0) throw new BusinessRuleException($"This record is posted to the ledger and cannot be changed ({string.Join(", ", bad)}). Reverse it instead.");
                break;
            case IPostable when entry.State == EntityState.Deleted && WasPosted(entry):
                throw new BusinessRuleException("Posted records cannot be deleted. Reverse them instead.");
        }
    }

    private static bool WasPosted(EntityEntry entry)
    {
        var status = entry.Metadata.FindProperty("Status");
        return status is not null && entry.OriginalValues[status] is DocStatus s && s == DocStatus.Posted;
    }

    private static string Serialize(EntityEntry entry, bool original)
    {
        var dict = new Dictionary<string, object?>();
        foreach (var p in entry.Properties)
        {
            if (p.Metadata.Name is "RowVersion" or "ConcurrencyStamp" or "SecurityStamp") continue;
            if (!original && entry.State == EntityState.Modified && !p.IsModified) continue;
            var sensitive = entry.Metadata.ClrType.GetProperty(p.Metadata.Name)?.GetCustomAttribute<SensitiveAttribute>() is not null || p.Metadata.Name == "PasswordHash";
            dict[p.Metadata.Name] = sensitive ? "***" : original ? p.OriginalValue : p.CurrentValue;
        }
        return JsonSerializer.Serialize(dict);
    }
}
