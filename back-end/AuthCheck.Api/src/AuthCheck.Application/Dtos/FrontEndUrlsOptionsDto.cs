using System.ComponentModel.DataAnnotations;

namespace AuthCheck.Application.Dtos;

public record FrontEndUrlsOptionsDto
{
    // Constante para evitar "magic strings"
    public const string SectionName = "FrontEndUrls";

    [Required(ErrorMessage = "WebClient URL es requerida")]
    [Url] // Valida que sea una URL válida
    public string WebClient { get; init; } = string.Empty;
}
