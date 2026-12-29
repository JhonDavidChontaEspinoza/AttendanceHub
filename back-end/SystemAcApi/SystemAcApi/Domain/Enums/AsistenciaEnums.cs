namespace SystemAcApi.Domain.Enums;

public enum TipoDocumentoIdentidad
{
    Dni = 1,
    CarnetExtranjeria = 2,
    Otro = 3
}

public enum TipoMarcacion
{
    Entrada = 1,
    SalidaAlmuerzo = 2,
    VolverAlmuerzo = 3,
    Salida = 4,
    Emergencia = 5
}

public enum MetodoIdentificacion
{
    Rfid = 1,
    Documento = 2,
    Manual = 3
}
