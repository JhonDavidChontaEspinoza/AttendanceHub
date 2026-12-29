namespace AuthCheck.Application.UseCases.User;

public record UserDto(string Id, string UserName, string Email, IEnumerable<string> Roles);
