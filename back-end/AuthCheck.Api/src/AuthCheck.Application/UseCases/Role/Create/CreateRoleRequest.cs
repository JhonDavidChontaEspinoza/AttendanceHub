namespace AuthCheck.Application.UseCases.Role.Create;

// Usamos un 'record' para DTOs inmutables y concisos.
public record CreateRoleRequest(string KeyName, Dictionary<string, string> Translations);