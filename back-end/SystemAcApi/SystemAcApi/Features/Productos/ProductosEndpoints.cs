using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Productos.Create;
using SystemAcApi.Features.Productos.Delete;
using SystemAcApi.Features.Productos.ImportarKardex.Disponibilidad;
using SystemAcApi.Features.Productos.ImportarKardex.Importar;
using SystemAcApi.Features.Productos.List;
using SystemAcApi.Features.Productos.Update;

namespace SystemAcApi.Features.Productos;

public static class ProductosEndpoints
{
    public static WebApplication MapProductosEndpoints(this WebApplication app)
    {
        app.MapCreateProductosEndpoint();
        app.MapUpdateProductosEndpoint();
        app.MapDeleteProductosEndpoint();
        app.MapListProductosEndpoint();
        app.MapDisponibilidadImportarKardexEndpoint();
        app.MapImportarKardexEndpoint();
        return app;
    }
}
