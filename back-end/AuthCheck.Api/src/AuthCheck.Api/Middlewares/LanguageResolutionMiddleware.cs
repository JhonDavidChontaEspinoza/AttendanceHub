using AuthCheck.Application.Interfaces;

namespace AuthCheck.Api.Middlewares;

public class LanguageResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ILanguageProvider languageProvider)
    {
        string language = "es"; // Default to Spanish

        if (context.Request.Headers.TryGetValue("Accept-Language", out var acceptLanguageValues))
        {
            var acceptLanguage = acceptLanguageValues.FirstOrDefault();
            if (!string.IsNullOrEmpty(acceptLanguage))
            {
                // Parse standard Accept-Language format (e.g. "en-US,en;q=0.9,es;q=0.8" -> "en")
                var primaryLang = acceptLanguage.Split(',')
                    .FirstOrDefault()?
                    .Split(';')
                    .FirstOrDefault()?
                    .Trim()
                    .ToLowerInvariant();

                if (primaryLang != null)
                {
                    if (primaryLang.StartsWith("en"))
                    {
                        language = "en";
                    }
                    else if (primaryLang.StartsWith("es"))
                    {
                        language = "es";
                    }
                }
            }
        }

        languageProvider.SetLanguage(language);
        await next(context);
    }
}
