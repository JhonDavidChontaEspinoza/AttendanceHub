using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Almacenes;
using SystemAcApi.Features.Asistencia;
using SystemAcApi.Features.Categorias;
using SystemAcApi.Features.Consultas;
using SystemAcApi.Features.Empleados;
using SystemAcApi.Features.Kardex;
using SystemAcApi.Features.Operaciones;
using SystemAcApi.Features.PresupuestosRacion;
using SystemAcApi.Features.Productos;
using SystemAcApi.Features.Requisiciones;
using SystemAcApi.Features.TiposComida;
using SystemAcApi.Features.TiposMovimiento;
using SystemAcApi.Features.UnidadesMedida;

namespace SystemAcApi.Common.Endpoints;

public static class EndpointExtensions
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        app.MapAlmacenesEndpoints();
        app.MapCategoriasEndpoints();
        app.MapProductosEndpoints();
        app.MapUnidadesMedidaEndpoints();
        app.MapOperacionesEndpoints();
        app.MapPresupuestosRacionEndpoints();
        app.MapTiposComidaEndpoints();
        app.MapTiposMovimientoEndpoints();
        app.MapRequisicionesEndpoints();
        app.MapKardexEndpoints();
        app.MapEmpleadosEndpoints();
        app.MapAsistenciaEndpoints();
        app.MapConsultasEndpoints();

        return app;
    }
}
