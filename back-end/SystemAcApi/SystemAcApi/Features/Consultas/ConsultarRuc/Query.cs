using MinimalCqrs;

namespace SystemAcApi.Features.Consultas.ConsultarRuc;

public sealed record Query(string Ruc) : IQuery<IHandlerResponse<Response>>;
