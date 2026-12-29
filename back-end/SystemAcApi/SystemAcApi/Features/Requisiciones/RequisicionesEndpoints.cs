using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Requisiciones.Aprobar;
using SystemAcApi.Features.Requisiciones.Cancel;
using SystemAcApi.Features.Requisiciones.Create;
using SystemAcApi.Features.Requisiciones.Despachar;
using SystemAcApi.Features.Requisiciones.GetById;
using SystemAcApi.Features.Requisiciones.List;
using SystemAcApi.Features.Requisiciones.Update;

namespace SystemAcApi.Features.Requisiciones;

public static class RequisicionesEndpoints
{
    public static WebApplication MapRequisicionesEndpoints(this WebApplication app)
    {
        app.MapCreateRequisicionesEndpoint();
        app.MapListRequisicionesEndpoint();
        app.MapGetByIdRequisicionesEndpoint();
        app.MapUpdateRequisicionesEndpoint();
        app.MapAprobarRequisicionesEndpoint();
        app.MapDespacharRequisicionesEndpoint();
        app.MapCancelRequisicionesEndpoint();
        return app;
    }
}
