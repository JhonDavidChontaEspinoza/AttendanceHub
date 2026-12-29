using SystemAcApi.Infrastructure.Persistence;

namespace SystemAcApi.Application.Kardex;

public class MovimientoInventarioService(AppDbContext db, IValorizacionService valorizacionService)
    : Features.Kardex.Shared.MovimientoInventarioService(db, valorizacionService)
{
}
