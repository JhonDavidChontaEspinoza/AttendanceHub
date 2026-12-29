namespace AuthCheck.Application.UseCases.Role.Update;

public record UpdateRoleRequest(string NewKeyName, Dictionary<string, string> Translations);