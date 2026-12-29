namespace AuthCheck.Application.Dtos;

public record PermissionDto
{
    public int PermissionId { get; init; }
    public string KeyName { get; init; } = string.Empty;
    public string? Icon { get; init; }
    public string ControlType { get; init; } = string.Empty;
    public string Path { get; init; } = string.Empty;
    public int? ParentId { get; init; }
    public int Order { get; init; }
    public List<PermissionDto> Children { get; set; } = []; // Para la estructura anidada
}
