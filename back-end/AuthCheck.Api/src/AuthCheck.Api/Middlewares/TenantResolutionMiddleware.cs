using AuthCheck.Application.Interfaces;
using AuthCheck.Domain.Entities;
using AuthCheck.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuthCheck.Api.Middlewares;

public class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ITenantProvider tenantProvider, AppDbContext dbContext)
    {
        Guid? resolvedTenantId = null;

        // 1. Intentar resolver por cabecera HTTP (útil para login, registro u otras operaciones)
        if (context.Request.Headers.TryGetValue("X-Tenant-Code", out var tenantCodeValues))
        {
            var tenantCode = tenantCodeValues.FirstOrDefault();
            if (!string.IsNullOrEmpty(tenantCode))
            {
                Tenant? tenant = null;

                if (Guid.TryParse(tenantCode, out var parsedGuid))
                {
                    tenant = await dbContext.Tenants
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(t => t.Id == parsedGuid);
                }

                if (tenant == null)
                {
                    tenant = await dbContext.Tenants
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(t => t.Code == tenantCode);
                }

                if (tenant != null)
                {
                    resolvedTenantId = tenant.Id;
                }
            }
        }

        // 2. Si no está en las cabeceras, intentar resolver desde la Claim del token JWT (usuarios autenticados)
        if (resolvedTenantId == null && context.User.Identity?.IsAuthenticated == true)
        {
            var tenantIdClaim = context.User.FindFirst("tenant_id")?.Value;
            if (Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                resolvedTenantId = tenantId;
            }
        }

        // 3. Establecer el ID de Tenant en el proveedor si fue resuelto
        if (resolvedTenantId.HasValue)
        {
            tenantProvider.SetTenantId(resolvedTenantId.Value);
        }

        await next(context);
    }
}
