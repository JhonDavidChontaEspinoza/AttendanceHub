global using UnidadMedida = SystemAcApi.Domain.Entities.UnidadMedida;

namespace SystemAcApi.Features.UnidadesMedida.Shared;

public sealed record UnidadMedidaModel(long Id, string CodigoSunat, string CodigoComercial, string Nombre, bool Activo);
