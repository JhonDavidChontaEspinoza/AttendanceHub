using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Asistencia.EstadoTerminal;
using SystemAcApi.Features.Asistencia.ListarRecientes;
using SystemAcApi.Features.Asistencia.RegistrarPorCodigo;

namespace SystemAcApi.Features.Asistencia;

public static class AsistenciaEndpoints
{
    public static WebApplication MapAsistenciaEndpoints(this WebApplication app)
    {
        app.MapRegistrarPorCodigoEndpoint();
        app.MapListarRecientesEndpoint();
        app.MapEstadoTerminalEndpoint();
        return app;
    }
}
