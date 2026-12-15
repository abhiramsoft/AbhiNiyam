using Microsoft.AspNetCore.Identity;

namespace AbhiRam.ERP.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public long? CompanyId { get; set; }
    public long? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool MustChangePassword { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public static class ErpClaims
{
    public const string Permission = "perm", CompanyId = "company_id", EmployeeId = "employee_id", FullName = "full_name";
}
