namespace AuthCheck.Domain.Entities;

public class Permission
{
    // Usamos ValueGeneratedNever porque los IDs vienen definidos desde el front-end
    //[System.ComponentModel.DataAnnotations.Schema.DatabaseGenerated(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    public string KeyName { get; set; } = string.Empty;
    public Dictionary<string, string> Translations { get; set; } = [];
    public string? Icon { get; set; }
    public string ControlType { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public int Order { get; set; }

    // Relación jerárquica (padre-hijo)
    public int? ParentId { get; set; }
    public virtual Permission? Parent { get; set; }
    public virtual ICollection<Permission> Children { get; set; } = new List<Permission>();

    public Guid TenantId { get; set; }
    public virtual Tenant Tenant { get; set; } = null!;
}