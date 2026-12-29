namespace SystemAcApi.Features.Categorias.Create;

public sealed record Response(long Id, string Nombre, string? Descripcion, bool Activo);
