namespace AuthCheck.Application.UseCases.User.Update;

public record UpdateUserRequest(string UserName, string Email, IEnumerable<string> Roles, string? Password = null);
