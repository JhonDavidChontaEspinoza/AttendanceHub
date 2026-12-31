using MinimalCqrs;
using SystemAcApi.Features.Consultas.Shared;

namespace SystemAcApi.Features.Consultas.ConsultarDni;

public sealed class Handler(ApisPeruClient apisPeruClient) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var validationError = ConsultasRules.ValidateDni(query.Dni, out var cleanDni);
        if (validationError is not null)
        {
            return Error(validationError);
        }

        var result = await apisPeruClient.ConsultarDniAsync(cleanDni, ct);
        if (!result.IsSuccess || result.Data is null)
        {
            return Error(result.ErrorMessage ?? "No se pudo consultar el DNI.");
        }

        var data = result.Data;
        var nombreCompleto = string.Join(
            ' ',
            new[] { data.Nombres, data.ApellidoPaterno, data.ApellidoMaterno }
                .Where(x => !string.IsNullOrWhiteSpace(x)));

        return Success(new Response(
            data.Dni,
            data.Nombres,
            data.ApellidoPaterno,
            data.ApellidoMaterno,
            nombreCompleto,
            data.CodVerifica));
    }
}
