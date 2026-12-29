using MinimalCqrs;

namespace SystemAcApi.Features.Almacenes.Update;

public sealed record AlmacenInput(string Nombre, string CodigoSunat);

public sealed record Command(long Id, AlmacenInput Body) : ICommand<IHandlerResponse<Response>>;
