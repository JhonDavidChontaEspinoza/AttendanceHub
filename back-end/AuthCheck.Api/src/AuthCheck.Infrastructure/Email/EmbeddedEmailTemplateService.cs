using AuthCheck.Application.Interfaces;
using System.Reflection;

namespace AuthCheck.Infrastructure.Email;

public class EmbeddedEmailTemplateService : IEmailTemplateService
{
    public EmbeddedEmailTemplateService()
    {
    }

    public async Task<string> GetTemplateAsync(string templateName, Dictionary<string, string> replacements)
    {
        //AuthCheck.Service\src\AuthCheck.Infrastructure
        var resourceName = $"AuthCheck.Infrastructure.Email.Templates.{templateName}";
        var assembly = Assembly.GetExecutingAssembly();
        string templateContent;

        using (var stream = assembly.GetManifestResourceStream(resourceName))
        {
            if (stream == null)
            {
                throw new FileNotFoundException($"No se encontró la plantilla de correo incrustada '{resourceName}'. " +
                    "Asegúrate de que la 'Acción de compilación' sea 'Recurso incrustado'.");
            }
            using (var reader = new StreamReader(stream))
            {
                templateContent = await reader.ReadToEndAsync();
            }
        }

        foreach (var rep in replacements)
        {
            templateContent = templateContent.Replace($"{{{{{rep.Key}}}}}", rep.Value);
        }

        return templateContent;
    }
}
