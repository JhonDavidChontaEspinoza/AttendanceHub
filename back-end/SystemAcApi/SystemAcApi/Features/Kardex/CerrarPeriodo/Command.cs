using MinimalCqrs;

namespace SystemAcApi.Features.Kardex.CerrarPeriodo;

public sealed record Command(int Anio, int Mes) : ICommand<IHandlerResponse<Response>>;
