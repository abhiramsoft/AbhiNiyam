using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Common;

namespace AbhiRam.ERP.Application.Services;

public static class Guard
{
    public static void Require(this ICurrentUser user, string permission)
    {
        if (!user.Has(permission)) throw new ForbiddenException($"You need the '{permission}' permission for this action.");
    }

    public static long RequireCompany(this ICurrentUser user) => user.CompanyId ?? throw new ForbiddenException("No company is set up for your account.");
    public static string RequireUser(this ICurrentUser user) => user.UserId ?? throw new ForbiddenException("Please sign in.");
    public static long RequireEmployee(this ICurrentUser user) => user.EmployeeId ?? throw new BusinessRuleException("Your login is not linked to an employee record yet. Ask a founder to link it.");

    public static async Task<T> FindOrThrow<T>(this IAppDbContext db, long id) where T : Entity
        => await db.Set<T>().FindAsync(id) ?? throw new BusinessRuleException($"{typeof(T).Name} {id} was not found.");
}
