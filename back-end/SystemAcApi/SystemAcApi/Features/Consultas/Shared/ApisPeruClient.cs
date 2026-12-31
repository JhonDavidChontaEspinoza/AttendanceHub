using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace SystemAcApi.Features.Consultas.Shared;

public sealed record ApisPeruResult<T>(bool IsSuccess, T? Data, string? ErrorMessage)
{
    public static ApisPeruResult<T> Success(T data) => new(true, data, null);
    public static ApisPeruResult<T> Failure(string message) => new(false, default, message);
}

public sealed record ApisPeruDniPayload(
    string Dni,
    string Nombres,
    string ApellidoPaterno,
    string ApellidoMaterno,
    string? CodVerifica);

public sealed record ApisPeruRucPayload(
    string Ruc,
    string RazonSocial,
    string? NombreComercial,
    string? Estado,
    string? Condicion,
    string? Direccion,
    string? Departamento,
    string? Provincia,
    string? Distrito,
    string? Ubigeo);

public sealed class ApisPeruClient(HttpClient httpClient, IConfiguration configuration)
{
    public Task<ApisPeruResult<ApisPeruDniPayload>> ConsultarDniAsync(string dni, CancellationToken ct) =>
        GetAsync(
            $"dni/{dni}",
            "No se encontraron datos para el DNI consultado.",
            root =>
            {
                var nombres = GetString(root, "nombres");
                var apellidoPaterno = GetString(root, "apellidoPaterno");
                var apellidoMaterno = GetString(root, "apellidoMaterno");

                if (string.IsNullOrWhiteSpace(nombres))
                {
                    return null;
                }

                return new ApisPeruDniPayload(
                    GetString(root, "dni") ?? dni,
                    nombres.Trim(),
                    (apellidoPaterno ?? string.Empty).Trim(),
                    (apellidoMaterno ?? string.Empty).Trim(),
                    GetString(root, "codVerifica"));
            },
            ct);

    public Task<ApisPeruResult<ApisPeruRucPayload>> ConsultarRucAsync(string ruc, CancellationToken ct) =>
        GetAsync(
            $"ruc/{ruc}",
            "No se encontraron datos para el RUC consultado.",
            root =>
            {
                var razonSocial = GetString(root, "razonSocial");
                if (string.IsNullOrWhiteSpace(razonSocial))
                {
                    return null;
                }

                return new ApisPeruRucPayload(
                    GetString(root, "ruc") ?? ruc,
                    razonSocial.Trim(),
                    GetString(root, "nombreComercial"),
                    GetString(root, "estado"),
                    GetString(root, "condicion"),
                    GetString(root, "direccion") ?? GetString(root, "direcion"),
                    GetString(root, "departamento"),
                    GetString(root, "provincia"),
                    GetString(root, "distrito"),
                    GetString(root, "ubigeo"));
            },
            ct);

    private async Task<ApisPeruResult<T>> GetAsync<T>(
        string path,
        string notFoundMessage,
        Func<JsonElement, T?> mapPayload,
        CancellationToken ct)
    {
        var token = (configuration["ApisPeru:Token"] ?? configuration["ApisPeru"])?.Trim();
        if (string.IsNullOrWhiteSpace(token) || token == "*")
        {
            return ApisPeruResult<T>.Failure("El token de APIsPeru no está configurado.");
        }

        HttpResponseMessage response;
        try
        {
            response = await httpClient.GetAsync($"{path}?token={Uri.EscapeDataString(token)}", ct);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return ApisPeruResult<T>.Failure("Tiempo de espera agotado al consultar APIsPeru.");
        }
        catch (HttpRequestException)
        {
            return ApisPeruResult<T>.Failure("No se pudo conectar con el servicio de APIsPeru.");
        }

        using (response)
        {
            var rawBody = await response.Content.ReadAsStringAsync(ct);

            if (string.IsNullOrWhiteSpace(rawBody))
            {
                return response.StatusCode == HttpStatusCode.NotFound
                    ? ApisPeruResult<T>.Failure(notFoundMessage)
                    : ApisPeruResult<T>.Failure($"APIsPeru respondió con estado {(int)response.StatusCode}.");
            }

            try
            {
                using var doc = JsonDocument.Parse(rawBody);
                var root = doc.RootElement;

                if (root.ValueKind != JsonValueKind.Object)
                {
                    return ApisPeruResult<T>.Failure("Respuesta inesperada del servicio APIsPeru.");
                }

                if (root.TryGetProperty("success", out var successProp) &&
                    successProp.ValueKind == JsonValueKind.False)
                {
                    var apiError = ExtractErrorMessage(root) ?? notFoundMessage;
                    return ApisPeruResult<T>.Failure(apiError);
                }

                if (!response.IsSuccessStatusCode)
                {
                    var apiError = ExtractErrorMessage(root) ??
                        $"Error al consultar APIsPeru (HTTP {(int)response.StatusCode}).";
                    return ApisPeruResult<T>.Failure(apiError);
                }

                var mapped = mapPayload(root);
                return mapped is null
                    ? ApisPeruResult<T>.Failure(notFoundMessage)
                    : ApisPeruResult<T>.Success(mapped);
            }
            catch (JsonException)
            {
                return ApisPeruResult<T>.Failure("No se pudo interpretar la respuesta del servicio APIsPeru.");
            }
        }
    }

    private static string? ExtractErrorMessage(JsonElement root)
    {
        var message = GetString(root, "message");
        if (!string.IsNullOrWhiteSpace(message))
        {
            return message;
        }

        if (root.TryGetProperty("error", out var errorProp) && errorProp.ValueKind == JsonValueKind.Object)
        {
            return GetString(errorProp, "message");
        }

        return null;
    }

    private static string? GetString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var prop))
        {
            return null;
        }

        return prop.ValueKind == JsonValueKind.String ? prop.GetString() : null;
    }
}
