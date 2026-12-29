using Microsoft.AspNetCore.Identity;

namespace AuthCheck.Domain.Entities;
// Esta es tu clase de usuario. 
// Aquí puedes añadir propiedades extra si lo necesitas 
// (ej: FirstName, LastName, ProfilePictureUrl, etc.)
public class ApplicationUser : IdentityUser
{
    // Ejemplo de propiedad personalizada:
    // public string? FirstName { get; set; }
    // public string? LastName { get; set; }

    public Guid TenantId { get; set; }
    public virtual Tenant Tenant { get; set; } = null!;
}
