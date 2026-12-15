using AbhiRam.ERP.Application.Abstractions;
using AbhiRam.ERP.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace AbhiRam.ERP.Application.Services;

/// <summary>Issues human-readable numbers. The caller's SaveChanges commits the increment (RowVersion guards races).</summary>
public sealed class NumberingService(IAppDbContext db, IClock clock, ICurrentUser user)
{
    public async Task<string> NextAsync(string prefix, bool yearly = true, int digits = 4, long? companyId = null)
    {
        var company = companyId ?? user.RequireCompany();
        var year = yearly ? clock.Today.Year : 0;
        var seq = db.Set<NumberSequence>().Local.FirstOrDefault(s => s.CompanyId == company && s.Prefix == prefix && s.Year == year)
                  ?? await db.Set<NumberSequence>().SingleOrDefaultAsync(s => s.CompanyId == company && s.Prefix == prefix && s.Year == year);
        if (seq is null)
        {
            seq = new NumberSequence { CompanyId = company, Prefix = prefix, Year = year, Next = 1 };
            db.Set<NumberSequence>().Add(seq);
        }
        var n = seq.Next++;
        var num = n.ToString().PadLeft(digits, '0');
        return yearly ? $"{prefix}-{year}-{num}" : $"{prefix}-{num}";
    }
}
