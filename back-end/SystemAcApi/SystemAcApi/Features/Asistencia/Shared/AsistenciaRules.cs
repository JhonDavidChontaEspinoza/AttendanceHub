using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Asistencia.Shared;

public static class AsistenciaRules
{
    public const int SegundosAntiRebote = 10;

    public static bool EsUnicaPorJornada(TipoMarcacion tipoMarcacion) =>
        tipoMarcacion is TipoMarcacion.Entrada or TipoMarcacion.Salida;

    public static string GetTipoLabel(TipoMarcacion tipoMarcacion) => tipoMarcacion switch
    {
        TipoMarcacion.Entrada => "Entrada",
        TipoMarcacion.SalidaAlmuerzo => "Salida a Almuerzo",
        TipoMarcacion.VolverAlmuerzo => "Volver de Almuerzo",
        TipoMarcacion.Salida => "Salida",
        TipoMarcacion.Emergencia => "Emergencia",
        _ => tipoMarcacion.ToString()
    };

    public static string? ValidateRegistro(string codigo, TipoMarcacion tipoMarcacion, string? notas)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            return "Debe ingresar o escanear un DNI o código RFID.";

        if (codigo.Trim().Length > 64)
            return "El código ingresado excede la longitud máxima permitida.";

        if (!Enum.IsDefined(tipoMarcacion))
            return "El tipo de marcación no es válido.";

        if (!string.IsNullOrWhiteSpace(notas) && notas.Trim().Length > 500)
            return "Las notas no deben exceder 500 caracteres.";

        return null;
    }

    public static DateOnly GetLimaDate(DateTime utcNow)
    {
        var tz = FindTimeZone("America/Lima") ?? FindTimeZone("SA Pacific Standard Time") ?? TimeZoneInfo.Utc;
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc), tz);
        return DateOnly.FromDateTime(local);
    }

    private static TimeZoneInfo? FindTimeZone(string id)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id);
        }
        catch (TimeZoneNotFoundException)
        {
            return null;
        }
        catch (InvalidTimeZoneException)
        {
            return null;
        }
    }
}
