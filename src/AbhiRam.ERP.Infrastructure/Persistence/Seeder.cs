using AbhiRam.ERP.Application.Security;
using AbhiRam.ERP.Domain.Platform;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AbhiRam.ERP.Infrastructure.Persistence;

/// <summary>Applies migrations and seeds only reference data: the 15 roles and their default permissions. No business data.</summary>
public static class Seeder
{
    public static async Task RunAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ErpDbContext>();
        await db.Database.MigrateAsync();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var name in Roles.All)
        {
            if (await roles.FindByNameAsync(name) is not null) continue;
            var role = new IdentityRole(name);
            await roles.CreateAsync(role);
            foreach (var p in Roles.Defaults[name].Distinct()) db.Set<RolePermission>().Add(new RolePermission { RoleId = role.Id, Permission = p });
        }
        // A permission added in a new release is granted to Founder and Director automatically.
        foreach (var name in new[] { Roles.Founder, Roles.Director })
        {
            var role = await roles.FindByNameAsync(name);
            if (role is null) continue;
            var have = await db.Set<RolePermission>().Where(p => p.RoleId == role.Id).Select(p => p.Permission).ToListAsync();
            foreach (var p in Permissions.All.Except(have)) db.Set<RolePermission>().Add(new RolePermission { RoleId = role.Id, Permission = p });
        }
        await db.SaveChangesAsync();
    }
}
