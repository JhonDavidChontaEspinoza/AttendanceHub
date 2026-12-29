using MinimalCqrs;

namespace SystemAcApi.Features.UnidadesMedida.Create;

public sealed record Command(string CodigoSunat, string CodigoComercial, string Nombre) : ICommand<IHandlerResponse<Response>>;
