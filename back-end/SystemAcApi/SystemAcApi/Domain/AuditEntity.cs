namespace SystemAcApi.Domain;

public abstract class AuditEntity
{
    public long Id { get; set; }
    public DateTime CreadoEn { get; set; }
    public string CreadoPor { get; set; } = "system";
    public DateTime? ModificadoEn { get; set; }
    public string? ModificadoPor { get; set; }
    public bool Activo { get; set; } = true;
}
