namespace AuthCheck.Application.Dtos;

public record UserDataDto
{
    public int Edad { get; init; }
    public List<string> Roles { get; init; } = [];
}
