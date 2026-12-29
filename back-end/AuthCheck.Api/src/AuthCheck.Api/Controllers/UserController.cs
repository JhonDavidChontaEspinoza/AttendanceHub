using AuthCheck.Application.UseCases.User.Create;
using AuthCheck.Application.UseCases.User.Delete;
using AuthCheck.Application.UseCases.User.GetAll;
using AuthCheck.Application.UseCases.User.GetById;
using AuthCheck.Application.UseCases.User.Update;
using Microsoft.AspNetCore.Mvc;
using ResultNet;

namespace AuthCheck.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(
    GetAllUsersUseCase getAllUsersUseCase,
    GetUserByIdUseCase getUserByIdUseCase,
    CreateUserUseCase createUserUseCase,
    UpdateUserUseCase updateUserUseCase,
    DeleteUserUseCase deleteUserUseCase) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        var result = await getAllUsersUseCase.ExecuteAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetUserById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserById(string id)
    {
        var result = await getUserByIdUseCase.ExecuteAsync(id);
        if (result.Status == ResultStatus.Failed)
        {
            return NotFound(new { message = result.Message });
        }
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest input, CancellationToken cancellationToken)
    {
        var result = await createUserUseCase.ExecuteAsync(input, cancellationToken);
        if (result.Status == ResultStatus.Failed)
        {
            return BadRequest(new
            {
                message = result.Message,
                code = result.Code,
                metaData = result.MetaData
            });
        }
        return CreatedAtRoute("GetUserById", new { id = result.Data.Id }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserRequest input)
    {
        var result = await updateUserUseCase.ExecuteAsync(id, input);
        if (result.Status == ResultStatus.Failed)
        {
            if (result.Message.Contains("no fue encontrado", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(new { message = result.Message });
            }
            return BadRequest(new { message = result.Message });
        }
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteUser(string id)
    {
        await deleteUserUseCase.ExecuteAsync(id);
        return NoContent();
    }
}
