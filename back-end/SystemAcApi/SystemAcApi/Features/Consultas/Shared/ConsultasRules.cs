using System.Text.RegularExpressions;

namespace SystemAcApi.Features.Consultas.Shared;

public static partial class ConsultasRules
{
    public static string? ValidateDni(string? dni, out string cleanDni)
    {
        cleanDni = (dni ?? string.Empty).Trim();
        if (!DniRegex().IsMatch(cleanDni))
        {
            return "El DNI debe contener exactamente 8 dígitos numéricos.";
        }

        return null;
    }

    public static string? ValidateRuc(string? ruc, out string cleanRuc)
    {
        cleanRuc = (ruc ?? string.Empty).Trim();
        if (!RucRegex().IsMatch(cleanRuc))
        {
            return "El RUC debe contener exactamente 11 dígitos numéricos.";
        }

        return null;
    }

    [GeneratedRegex(@"^\d{8}$")]
    private static partial Regex DniRegex();

    [GeneratedRegex(@"^\d{11}$")]
    private static partial Regex RucRegex();
}
