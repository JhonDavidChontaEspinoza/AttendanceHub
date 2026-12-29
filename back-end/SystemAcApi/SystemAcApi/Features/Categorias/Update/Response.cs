namespace SystemAcApi.Features.Categorias.Update;

public sealed record Response(long Id, string Nombre, string? Descripcion, bool Activo);
