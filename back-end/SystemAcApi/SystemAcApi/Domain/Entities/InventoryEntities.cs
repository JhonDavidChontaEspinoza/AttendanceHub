using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Domain.Entities;

public sealed class Requisicion : AuditEntity
{
    public TipoRequisicion Tipo { get; set; } = TipoRequisicion.Ordinaria;
    public long OperacionId { get; set; }
    public OperacionCampamento Operacion { get; set; } = null!;
    public DateOnly FechaSolicitud { get; set; }
    public DateOnly FechaProduccion { get; set; }
    public EstadoRequisicion Estado { get; set; } = EstadoRequisicion.Borrador;
    public long AlmacenId { get; set; }
    public Almacen Almacen { get; set; } = null!;
    public string? MotivoEspecial { get; set; }
    public string? AprobadoPor { get; set; }
    public string? DespachadoPor { get; set; }
    public List<RequisicionComida> Comidas { get; set; } = [];
    public List<RequisicionDetalle> Detalles { get; set; } = [];
}

public sealed class RequisicionComida : AuditEntity
{
    public long RequisicionId { get; set; }
    public Requisicion Requisicion { get; set; } = null!;
    public long TipoComidaId { get; set; }
    public TipoComida TipoComida { get; set; } = null!;
    public int Raciones { get; set; }
    public decimal PresupuestoRacion { get; set; }
    public long OperacionId { get; set; }
    public DateOnly FechaProduccion { get; set; }
    public bool Anulada { get; set; }
}

public sealed class RequisicionDetalle : AuditEntity
{
    public long RequisicionId { get; set; }
    public Requisicion Requisicion { get; set; } = null!;
    public long ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public decimal CostoUnitario { get; set; }
    public decimal CantidadDesayuno { get; set; }
    public decimal CantidadAlmuerzo { get; set; }
    public decimal CantidadCena { get; set; }
    public decimal CantidadEspecial { get; set; }
}

public sealed class Despacho : AuditEntity
{
    public long RequisicionId { get; set; }
    public Requisicion Requisicion { get; set; } = null!;
    public DateTime Fecha { get; set; }
    public long UsuarioId { get; set; }
    public long MovimientoId { get; set; }
    public MovimientoCabecera Movimiento { get; set; } = null!;
}

public sealed class MovimientoCabecera : AuditEntity
{
    public DateTime Fecha { get; set; }
    public long TipoMovimientoId { get; set; }
    public TipoMovimiento TipoMovimiento { get; set; } = null!;
    public long? AlmacenOrigenId { get; set; }
    public Almacen? AlmacenOrigen { get; set; }
    public long? AlmacenDestinoId { get; set; }
    public Almacen? AlmacenDestino { get; set; }
    public string Documento { get; set; } = string.Empty;
    public long? RequisicionId { get; set; }
    public Requisicion? Requisicion { get; set; }
    public EstadoMovimiento Estado { get; set; } = EstadoMovimiento.Registrado;
    public List<MovimientoDetalle> Detalles { get; set; } = [];
}

public sealed class MovimientoDetalle : AuditEntity
{
    public long MovimientoId { get; set; }
    public MovimientoCabecera Movimiento { get; set; } = null!;
    public long ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal CostoTotal { get; set; }
    public decimal SaldoResultante { get; set; }
    public decimal CostoPromedioResultante { get; set; }
}

public sealed class SaldoProductoAlmacen : AuditEntity
{
    public long ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public long AlmacenId { get; set; }
    public Almacen Almacen { get; set; } = null!;
    public decimal Stock { get; set; }
    public decimal CostoPromedio { get; set; }
    public uint Version { get; set; }
}

public sealed class CierrePeriodo : AuditEntity
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public EstadoCierrePeriodo Estado { get; set; } = EstadoCierrePeriodo.Abierto;
    public DateTime? CerradoEn { get; set; }
    public string? CerradoPor { get; set; }
    public List<CierrePeriodoSaldo> Saldos { get; set; } = [];
}

public sealed class CierrePeriodoSaldo : AuditEntity
{
    public long CierreId { get; set; }
    public CierrePeriodo CierrePeriodo { get; set; } = null!;
    public long ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public long AlmacenId { get; set; }
    public Almacen Almacen { get; set; } = null!;
    public decimal StockInicial { get; set; }
    public decimal ValorInicial { get; set; }
    public decimal StockFinal { get; set; }
    public decimal ValorFinal { get; set; }
}
