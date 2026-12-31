using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Consultas.ConsultarDni;
using SystemAcApi.Features.Consultas.ConsultarRuc;

namespace SystemAcApi.Features.Consultas;

public static class ConsultasEndpoints
{
    public static WebApplication MapConsultasEndpoints(this WebApplication app)
    {
        app.MapConsultarDniEndpoint();
        app.MapConsultarRucEndpoint();
        return app;
    }
}
