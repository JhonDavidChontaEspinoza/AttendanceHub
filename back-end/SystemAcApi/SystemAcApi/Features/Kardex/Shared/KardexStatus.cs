using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Kardex.Shared;

public static class KardexStatus
{
    public const EstadoMovimiento Registrado = EstadoMovimiento.Registrado;
    public const EstadoMovimiento Anulado = EstadoMovimiento.Anulado;
    public const EstadoCierrePeriodo Abierto = EstadoCierrePeriodo.Abierto;
    public const EstadoCierrePeriodo Cerrado = EstadoCierrePeriodo.Cerrado;
}
