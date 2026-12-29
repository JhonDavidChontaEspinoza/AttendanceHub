using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Empleados.Create;
using SystemAcApi.Features.Empleados.Delete;
using SystemAcApi.Features.Empleados.List;
using SystemAcApi.Features.Empleados.Update;

namespace SystemAcApi.Features.Empleados;

public static class EmpleadosEndpoints
{
    public static WebApplication MapEmpleadosEndpoints(this WebApplication app)
    {
        app.MapCreateEmpleadoEndpoint();
        app.MapUpdateEmpleadoEndpoint();
        app.MapDeleteEmpleadoEndpoint();
        app.MapListEmpleadosEndpoint();
        return app;
    }
}
