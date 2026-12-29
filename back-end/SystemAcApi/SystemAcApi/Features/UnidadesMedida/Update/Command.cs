using MinimalCqrs;

namespace SystemAcApi.Features.UnidadesMedida.Update;

public sealed record UnidadMedidaInput(string CodigoSunat, string CodigoComercial, string Nombre);

public sealed record Command(long Id, UnidadMedidaInput Body) : ICommand<IHandlerResponse<Response>>;
