using AuthCheck.Application.UseCases.Tenant.Create;
using AuthCheck.Application.UseCases.Tenant.GetAll;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCheck.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TenantsController(CreateTenantUseCase createTenantUseCase) : ControllerBase
{
    private static readonly Guid MasterTenantId = Guid.Parse("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11");

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllTenants([FromServices] GetAllTenantsUseCase useCase, CancellationToken cancellationToken)
    {
        var userTenantClaim = User.FindFirst("tenant_id")?.Value;
        if (string.IsNullOrEmpty(userTenantClaim) || Guid.Parse(userTenantClaim) != MasterTenantId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Solo administradores de la plataforma (Master Tenant) pueden ver la lista de clientes." });
        }

        var result = await useCase.ExecuteAsync(cancellationToken);
        return Ok(result.Data);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateTenant([FromBody] CreateTenantRequest request, CancellationToken cancellationToken)
    {
        // Verificar que el usuario pertenece al Master Tenant
        var userTenantClaim = User.FindFirst("tenant_id")?.Value;
        if (string.IsNullOrEmpty(userTenantClaim) || Guid.Parse(userTenantClaim) != MasterTenantId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Solo administradores de la plataforma (Master Tenant) pueden registrar nuevos clientes." });
        }

        var response = await createTenantUseCase.ExecuteAsync(request, cancellationToken);
        return Ok(response);
    }
}
