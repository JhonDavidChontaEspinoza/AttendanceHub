global using OperacionCampamento = SystemAcApi.Domain.Entities.OperacionCampamento;

namespace SystemAcApi.Features.Operaciones.Shared;

public sealed record OperacionModel(long Id, string Codigo, string Nombre, bool Activo);
