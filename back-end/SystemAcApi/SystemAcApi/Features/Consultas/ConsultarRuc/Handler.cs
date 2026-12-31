using MinimalCqrs;
using SystemAcApi.Features.Consultas.Shared;

namespace SystemAcApi.Features.Consultas.ConsultarRuc;

public sealed class Handler(ApisPeruClient apisPeruClient) : Handler<Query, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Query query, CancellationToken ct)
    {
        var validationError = ConsultasRules.ValidateRuc(query.Ruc, out var cleanRuc);
        if (validationError is not null)
        {
            return Error(validationError);
        }

        var result = await apisPeruClient.ConsultarRucAsync(cleanRuc, ct);
        if (!result.IsSuccess || result.Data is null)
        {
            return Error(result.ErrorMessage ?? "No se pudo consultar el RUC.");
        }

        var data = result.Data;
        return Success(new Response(
            data.Ruc,
            data.RazonSocial,
            data.NombreComercial,
            data.Estado,
            data.Condicion,
            data.Direccion,
            data.Departamento,
            data.Provincia,
            data.Distrito,
            data.Ubigeo));
    }
}
