namespace AuthCheck.Application.Dtos;

public record PermissionTreeViewDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Icon { get; init; }
    public string ControlType { get; init; } = string.Empty;
    public int? ParentId { get; init; }
    public int Order { get; init; }
    public List<PermissionTreeViewDto> Children { get; set; } = []; // Para la estructura anidada
}
