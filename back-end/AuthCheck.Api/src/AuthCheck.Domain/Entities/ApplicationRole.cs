using Microsoft.AspNetCore.Identity;

namespace AuthCheck.Domain.Entities;

public class ApplicationRole : IdentityRole
{
    public ApplicationRole() : base()
    {
    }

    public ApplicationRole(string roleName) : base(roleName)
    {
        KeyName = roleName;
    }

    public string KeyName { get; set; } = string.Empty;
    public Dictionary<string, string> Translations { get; set; } = [];

    public Guid TenantId { get; set; }
    public virtual Tenant Tenant { get; set; } = null!;
}
