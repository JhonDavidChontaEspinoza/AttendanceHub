using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Kardex.CerrarPeriodo;

public sealed record Response(long Id, int Anio, int Mes, EstadoCierrePeriodo Estado);
