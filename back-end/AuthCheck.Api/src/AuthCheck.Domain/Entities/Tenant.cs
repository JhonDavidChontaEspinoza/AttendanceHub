namespace AuthCheck.Domain.Entities;

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    // Nuevo campo para el límite
    public int MaxUsers { get; set; } = 3; // Valor por defecto, ej. 3
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
}
