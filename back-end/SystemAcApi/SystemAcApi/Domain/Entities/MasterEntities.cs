using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Domain.Entities;

public sealed class UnidadMedida : AuditEntity
{
    public string CodigoSunat { get; set; } = string.Empty;
    public string CodigoComercial { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
}

public sealed class OperacionCampamento : AuditEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
}

public sealed class TipoComida : AuditEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
}

public sealed class TipoMovimiento : AuditEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public NaturalezaMovimiento Naturaleza { get; set; }
}

public sealed class PresupuestoRacion : AuditEntity
{
    public long OperacionId { get; set; }
    public OperacionCampamento Operacion { get; set; } = null!;
    public long TipoComidaId { get; set; }
    public TipoComida TipoComida { get; set; } = null!;
    public decimal Monto { get; set; }
    public DateTime VigenteDesde { get; set; }
    public DateTime? VigenteHasta { get; set; }
}

public sealed class Almacen : AuditEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string CodigoSunat { get; set; } = string.Empty;
}

public sealed class Categoria : AuditEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}

public sealed class Producto : AuditEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal PrecioReferencia { get; set; }
    public long UnidadMedidaId { get; set; }
    public UnidadMedida UnidadMedida { get; set; } = null!;
    public long CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
}
