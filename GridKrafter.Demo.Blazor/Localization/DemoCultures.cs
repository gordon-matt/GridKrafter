using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace GridKrafter.Demo.Localization;

/// <summary>UI cultures the demos offer. The packs cover the same set.</summary>
public static class DemoCultures
{
    /// <summary>Culture names, in the order the switcher lists them.</summary>
    public static readonly string[] All =
    [
        "en", "fr-FR", "fr-CA", "de-DE", "de-AT", "es-ES", "es-MX", "pt-BR", "pt-PT",
        "zh-Hans", "zh-Hant", "ja", "ko", "ar", "he", "hi", "it", "nl", "pl", "ru", "tr", "sv", "vi", "id",
    ];

    /// <summary>Cookie culture only, so a saved choice follows the visitor between pages.</summary>
    /// <returns>The localization options for the demo.</returns>
    public static RequestLocalizationOptions Options()
    {
        var cultures = All.Select(static code => new CultureInfo(code)).ToList();
        return new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("en"),
            SupportedCultures = cultures,
            SupportedUICultures = cultures,
            RequestCultureProviders = [new CookieRequestCultureProvider()],
        };
    }

    /// <summary>Saves the culture cookie and returns to the page that asked.</summary>
    /// <param name="app">The demo application.</param>
    public static void MapDemoCulture(this WebApplication app) => app.MapGet("/culture/{culture}", (string culture, string? returnUrl, HttpContext http) =>
    {
        if (All.Contains(culture, StringComparer.OrdinalIgnoreCase))
        {
            http.Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Path = "/",
                });
        }

        return Results.LocalRedirect(LocalReturn(returnUrl));
    });

    private static string LocalReturn(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl)
        && returnUrl.StartsWith('/')
        && !returnUrl.StartsWith("//")
        && !returnUrl.Contains('\\')
            ? returnUrl
            : "/";
}