using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Application.Services;
using AbhiRam.ERP.Infrastructure.Identity;
using AbhiRam.ERP.Infrastructure.Persistence;
using AbhiRam.ERP.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AbhiRam.ERP.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddErpInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IClock, CompanyClock>();
        services.AddScoped<HttpCurrentUser>();
        services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<HttpCurrentUser>());
        services.AddDbContext<ErpDbContext>(o => o.UseSqlServer(config.GetConnectionString("Erp") ?? throw new InvalidOperationException("ConnectionStrings:Erp is not configured."),
            // No automatic retry: ledger postings use explicit transactions, which a retrying strategy does not allow.
            sql => { sql.MigrationsHistoryTable("__EFMigrationsHistory", "Platform"); }));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<ErpDbContext>());

        services.AddIdentity<ApplicationUser, IdentityRole>(o =>
            {
                o.Password.RequiredLength = 10;
                o.Password.RequireNonAlphanumeric = true;
                o.Password.RequireUppercase = true;
                o.Password.RequireDigit = true;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                o.User.RequireUniqueEmail = true;
                o.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<ErpDbContext>()
            .AddDefaultTokenProviders()
            .AddClaimsPrincipalFactory<ErpClaimsFactory>();
        services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(1));

        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddSingleton<IAuthorizationHandler, PermissionHandler>();

        services.AddScoped<INotifier, Notifier>();
        services.AddScoped<IEmailSender, OutboxEmailSender>();
        if (!string.IsNullOrWhiteSpace(config["Storage:BlobConnection"])) services.AddSingleton<IFileStore, BlobFileStore>();
        else services.AddSingleton<IFileStore, LocalFileStore>();
        services.AddHostedService<EmailSenderJob>();
        services.AddSingleton<ReminderJob>();
        services.AddHostedService(sp => sp.GetRequiredService<ReminderJob>());

        services.AddScoped<NumberingService>();
        services.AddScoped<PostingService>();
        services.AddScoped<ProjectService>();
        services.AddScoped<TimesheetService>();
        services.AddScoped<PayrollService>();
        services.AddScoped<PeopleService>();
        services.AddScoped<WorkflowService>();
        services.AddScoped<ReportService>();
        return services;
    }
}
