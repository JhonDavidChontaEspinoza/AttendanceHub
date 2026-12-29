using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Requisiciones.Shared;

public static class RequisicionStatus
{
    public const EstadoRequisicion Borrador = EstadoRequisicion.Borrador;
    public const EstadoRequisicion Aprobada = EstadoRequisicion.Aprobada;
    public const EstadoRequisicion Despachada = EstadoRequisicion.Despachada;
    public const EstadoRequisicion Anulada = EstadoRequisicion.Anulada;
}
