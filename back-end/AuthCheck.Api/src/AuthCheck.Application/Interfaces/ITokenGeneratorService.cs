namespace AuthCheck.Application.Interfaces;
// Abstrae la creación de tokens.
public interface ITokenGeneratorService
{
    (string Token, DateTime Expiration, int ExpirationInSeconds) GenerateToken(Guid userId, string userName, IList<string> roles, Guid tenantId);
}