using Microsoft.AspNetCore.Builder;
using SystemAcApi.Features.Kardex.CerrarPeriodo;
using SystemAcApi.Features.Kardex.ConsultarFisico;
using SystemAcApi.Features.Kardex.ConsultarStockValorizado;
using SystemAcApi.Features.Kardex.ConsultarValorizado;
using SystemAcApi.Features.Kardex.RegistrarAjuste;
using SystemAcApi.Features.Kardex.RegistrarEntrada;
using SystemAcApi.Features.Kardex.RegistrarTransferencia;

namespace SystemAcApi.Features.Kardex;

public static class KardexEndpoints
{
    public static WebApplication MapKardexEndpoints(this WebApplication app)
    {
        app.MapRegistrarEntradaEndpoint();
        app.MapRegistrarAjusteEndpoint();
        app.MapRegistrarTransferenciaEndpoint();
        app.MapConsultarFisicoEndpoint();
        app.MapConsultarValorizadoEndpoint();
        app.MapConsultarStockValorizadoEndpoint();
        app.MapCerrarPeriodoEndpoint();
        return app;
    }
}
