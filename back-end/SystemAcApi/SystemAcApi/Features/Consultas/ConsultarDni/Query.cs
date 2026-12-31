using MinimalCqrs;

namespace SystemAcApi.Features.Consultas.ConsultarDni;

public sealed record Query(string Dni) : IQuery<IHandlerResponse<Response>>;
