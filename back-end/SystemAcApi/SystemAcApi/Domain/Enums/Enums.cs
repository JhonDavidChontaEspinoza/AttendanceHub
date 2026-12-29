namespace SystemAcApi.Domain.Enums;

public enum NaturalezaMovimiento
{
    Entrada = 1,
    Salida = 2,
    Neutro = 3
}

public enum TipoRequisicion
{
    Ordinaria = 1,
    Especial = 2
}

public enum EstadoRequisicion
{
    Borrador = 1,
    Aprobada = 2,
    Despachada = 3,
    Anulada = 4
}

public enum EstadoMovimiento
{
    Registrado = 1,
    Anulado = 2
}

public enum EstadoCierrePeriodo
{
    Abierto = 1,
    Cerrado = 2
}
