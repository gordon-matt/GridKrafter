using System.Globalization;

namespace GridKrafter.Demo.Blazor.Widgets;

/// <summary>Looks up demo catalog keys through the widget's own language.</summary>
internal static class DemoText
{
    /// <summary>The string for a catalog key.</summary>
    public static string Get(this WidgetContext? context, string key) => context?.Text[key] ?? key;

    /// <summary>Translates a value when it is a catalog key.</summary>
    public static string Show(this WidgetContext? context, string? value) => context?.Text.Display(value) ?? value ?? string.Empty;

    /// <summary>The string for a catalog key, with placeholders filled in.</summary>
    public static string Format(this WidgetContext? context, string key, params object?[] args) => context?.Text.Format(key, args) ?? key;

    /// <summary>The culture for dates. Money in the demos stays in en-US.</summary>
    public static CultureInfo Dates(this WidgetContext? context) =>
        context?.Text.Culture is { Name.Length: > 0 } culture ? culture : CultureInfo.GetCultureInfo("en-GB");
}