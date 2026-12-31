using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Domain.Entities;

public sealed class Empleado : AuditEntity
{
    public TipoDocumentoIdentidad TipoDocumento { get; set; } = TipoDocumentoIdentidad.Dni;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string? CodigoRfid { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Cargo { get; set; }
    public long? OperacionId { get; set; }
    public OperacionCampamento? Operacion { get; set; }
}

public sealed class TerminalMarcacion : AuditEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public long? OperacionId { get; set; }
    public OperacionCampamento? Operacion { get; set; }
}

public sealed class MarcacionAsistencia : AuditEntity
{
    public long EmpleadoId { get; set; }
    public Empleado Empleado { get; set; } = null!;
    public long? TerminalId { get; set; }
    public TerminalMarcacion? Terminal { get; set; }
    public long? OperacionId { get; set; }
    public OperacionCampamento? Operacion { get; set; }
    public TipoMarcacion TipoMarcacion { get; set; }
    public MetodoIdentificacion MetodoIdentificacion { get; set; }
    public string CodigoLeido { get; set; } = string.Empty;
    public DateTime FechaHoraUtc { get; set; }
    public DateTime? HoraEntradaComputadaUtc { get; set; }
    public DateOnly FechaJornada { get; set; }
    public string? Notas { get; set; }
    public bool EsAlerta { get; set; }
}
