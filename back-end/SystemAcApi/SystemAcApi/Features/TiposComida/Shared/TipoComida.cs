global using TipoComida = SystemAcApi.Domain.Entities.TipoComida;

namespace SystemAcApi.Features.TiposComida.Shared;

public sealed record TipoComidaModel(long Id, string Codigo, string Nombre);
