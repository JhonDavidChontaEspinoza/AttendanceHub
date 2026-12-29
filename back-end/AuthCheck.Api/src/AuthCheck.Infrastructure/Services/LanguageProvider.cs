using AuthCheck.Application.Interfaces;

namespace AuthCheck.Infrastructure.Services;

public class LanguageProvider : ILanguageProvider
{
    public string CurrentLanguage { get; private set; } = "es"; // Default to Spanish

    public void SetLanguage(string language)
    {
        if (string.IsNullOrWhiteSpace(language)) return;
        CurrentLanguage = language.Trim().ToLowerInvariant();
    }
}
