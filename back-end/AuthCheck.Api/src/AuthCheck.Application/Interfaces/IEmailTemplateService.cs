namespace AuthCheck.Application.Interfaces;

public interface IEmailTemplateService
{
    Task<string> GetTemplateAsync(string templateName, Dictionary<string, string> replacements);
}