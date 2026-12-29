namespace AuthCheck.Application.UseCases.User.Create;

public record CreateUserRequest(string UserName, string Email, string Password, IEnumerable<string> Roles);
