using SystemAcApi.Domain.Enums;

namespace SystemAcApi.Features.Empleados.Shared;

public static class EmpleadoRules
{
    public static string? Validate(
        TipoDocumentoIdentidad tipoDocumento,
        string numeroDocumento,
        string? codigoRfid,
        string nombres,
        string apellidos)
    {
        if (!Enum.IsDefined(tipoDocumento))
            return "El tipo de documento no es válido.";

        var doc = numeroDocumento?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(doc))
            return "El número de documento es requerido.";

        if (doc.Length > 20)
            return "El número de documento no debe exceder 20 caracteres.";

        if (tipoDocumento == TipoDocumentoIdentidad.Dni && (doc.Length != 8 || !doc.All(char.IsDigit)))
            return "El DNI debe tener exactamente 8 dígitos numéricos.";

        if (!string.IsNullOrWhiteSpace(codigoRfid) && codigoRfid.Trim().Length > 64)
            return "El código RFID no debe exceder 64 caracteres.";

        if (string.IsNullOrWhiteSpace(nombres))
            return "Los nombres del empleado son requeridos.";

        if (string.IsNullOrWhiteSpace(apellidos))
            return "Los apellidos del empleado son requeridos.";

        return null;
    }

    public static string? NormalizeRfid(string? codigoRfid)
        => string.IsNullOrWhiteSpace(codigoRfid) ? null : codigoRfid.Trim();
}
