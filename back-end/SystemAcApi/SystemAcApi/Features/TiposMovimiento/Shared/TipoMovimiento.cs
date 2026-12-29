global using TipoMovimiento = SystemAcApi.Domain.Entities.TipoMovimiento;
using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.TiposMovimiento.Shared;

public sealed record TipoMovimientoModel(long Id, string Codigo, string Nombre, NaturalezaMovimiento Naturaleza);
