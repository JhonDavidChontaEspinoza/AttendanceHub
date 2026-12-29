namespace AuthCheck.Application.Interfaces;

public interface ILanguageProvider
{
    string CurrentLanguage { get; }
    void SetLanguage(string language);
}
