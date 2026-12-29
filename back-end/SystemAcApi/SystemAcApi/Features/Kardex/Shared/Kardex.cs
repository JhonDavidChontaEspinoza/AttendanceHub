global using MovimientoCabecera = SystemAcApi.Domain.Entities.MovimientoCabecera;
global using MovimientoDetalle = SystemAcApi.Domain.Entities.MovimientoDetalle;
global using SaldoProductoAlmacen = SystemAcApi.Domain.Entities.SaldoProductoAlmacen;
global using CierrePeriodo = SystemAcApi.Domain.Entities.CierrePeriodo;
global using CierrePeriodoSaldo = SystemAcApi.Domain.Entities.CierrePeriodoSaldo;

namespace SystemAcApi.Features.Kardex.Shared;

public sealed record LineaEntradaInput(long ProductoId, decimal Cantidad, decimal CostoUnitario);
public sealed record LineaTransferenciaInput(long ProductoId, decimal Cantidad);
