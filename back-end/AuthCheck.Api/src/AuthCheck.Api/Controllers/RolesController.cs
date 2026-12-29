using AuthCheck.Application.UseCases.Role.Create;
using AuthCheck.Application.UseCases.Role.Delete;
using AuthCheck.Application.UseCases.Role.GetAll;
using AuthCheck.Application.UseCases.Role.GetById;
using AuthCheck.Application.UseCases.Role.GetByTenant;
using AuthCheck.Application.UseCases.Role.Update;
using Microsoft.AspNetCore.Mvc;
using ResultNet;

namespace AuthCheck.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController(
    CreateRoleUseCase createRoleUseCase,
    GetAllRolesUseCase getAllRolesUseCase,
    UpdateRoleUseCase updateRoleUseCase,
    DeleteRoleUseCase deleteRoleUseCase,
    GetRoleByIdUseCase getRoleByIdUseCase,
    GetRolesByTenantIdUseCase getRolesByTenantIdUseCase) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest input, CancellationToken cancellationToken)
    {
        var result = await createRoleUseCase.ExecuteAsync(input, cancellationToken);
        // Devolvemos 201 Created con la ubicación del nuevo recurso (opcional pero buena práctica)
        return CreatedAtAction(nameof(GetRoleById), new { id = result.Id }, result);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllRoles(CancellationToken cancellationToken)
    {
        var roles = await getAllRolesUseCase.ExecuteAsync(cancellationToken);
        return Ok(roles);
    }

    [HttpGet("by-tenant/{tenantId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRolesByTenant(Guid tenantId, CancellationToken cancellationToken)
    {
        var result = await getRolesByTenantIdUseCase.ExecuteAsync(tenantId, cancellationToken);
        return Ok(result.Data);
    }

    [HttpGet("{id}", Name = "GetRoleById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRoleById(string id)
    {
        var result = await getRoleByIdUseCase.ExecuteAsync(id);
        if (result.Status == ResultStatus.Failed)
        {
            return NotFound(new { message = result.Message });
        }
        return Ok(result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRole(string id, [FromBody] UpdateRoleRequest input, CancellationToken cancellationToken)
    {
        await updateRoleUseCase.ExecuteAsync(id, input, cancellationToken);
        return NoContent(); // 204 es la respuesta estándar para un PUT exitoso sin contenido.
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteRole(string id, CancellationToken cancellationToken)
    {
        await deleteRoleUseCase.ExecuteAsync(id, cancellationToken);
        return NoContent();
    }
}