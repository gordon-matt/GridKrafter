using System.Reflection;
using Localize;

namespace GridKrafter.Localization;

/// <summary>
/// Resolves dashboard text from the Localize packs in this assembly.
/// A host adds or overrides a language by dropping <c>{tag}.json</c> in
/// <see cref="GridKrafterLocalizationOptions.Directory"/>, or in <c>GridKrafter/Locales</c> beside the app.
/// Keys are Pascal case, such as <c>Widget.Collapse</c>. A file may also use the full
/// <c>GridKrafter/Widget.Collapse</c> key. Missing keys fall back through parent tags to English.
/// </summary>
public sealed class GridKrafterLocaleCatalog : IGridKrafterLocalizer
{
    private const string RtlKey = "@rtl";

    private static readonly string[] RightToLeft = ["ar", "he", "fa", "ur", "ps", "sd", "dv", "yi", "ug"];

    private readonly Dictionary<string, Dictionary<string, string>> catalogs;

    /// <summary>
    /// Initializes a new instance of the <see cref="GridKrafterLocaleCatalog"/> class.
    /// </summary>
    /// <param name="options">Where to find extra language files.</param>
    public GridKrafterLocaleCatalog(GridKrafterLocalizationOptions options)
    {
        catalogs = LoadPacks();
        LoadDirectory(options.Directory);
        LoadDirectory(Path.Combine(AppContext.BaseDirectory, "GridKrafter", "Locales"));
        RebuildLanguages();
    }

    /// <summary>Built-in packs, listed before <see cref="Shared"/> so the static constructor can see them.</summary>
    private static readonly Type[] BuiltInPacks =
    [
        typeof(LanguagePackInvariant), typeof(LanguagePackEn), typeof(LanguagePackAr),
        typeof(LanguagePackDeAT), typeof(LanguagePackDeDE), typeof(LanguagePackEsES), typeof(LanguagePackEsMX),
        typeof(LanguagePackFrCA), typeof(LanguagePackFrFR), typeof(LanguagePackHe), typeof(LanguagePackHi),
        typeof(LanguagePackId), typeof(LanguagePackIt), typeof(LanguagePackJa), typeof(LanguagePackKo),
        typeof(LanguagePackNl), typeof(LanguagePackPl), typeof(LanguagePackPtBR), typeof(LanguagePackPtPT),
        typeof(LanguagePackRu), typeof(LanguagePackSv), typeof(LanguagePackTr), typeof(LanguagePackVi),
        typeof(LanguagePackZhHans), typeof(LanguagePackZhHant),
    ];

    /// <summary>
    /// Gets the catalog used when no localizer is registered: the built-in languages plus any files beside the app.
    /// </summary>
    public static GridKrafterLocaleCatalog Shared { get; } = new(new GridKrafterLocalizationOptions());

    /// <inheritdoc/>
    public IReadOnlyList<GridKrafterLanguage> Languages { get; private set; } = [];

    /// <inheritdoc/>
    public GridKrafterText Resolve(string? languageTag)
    {
        string requested = string.IsNullOrWhiteSpace(languageTag)
            ? CurrentTag()
            : languageTag.Trim().Replace('_', '-');
        List<Dictionary<string, string>> chain = [];
        string? matched = null;

        foreach (string tag in FallbackTags(requested))
        {
            if (!catalogs.TryGetValue(tag, out var catalog))
            {
                continue;
            }

            matched ??= tag;
            chain.Add(catalog);
        }

        string language = matched ?? "en";
        var culture = TryCulture(language);
        bool rtl = culture?.TextInfo.IsRightToLeft == true || RightToLeft.Contains(LanguageOf(language), StringComparer.OrdinalIgnoreCase)
            || chain.Any(catalog => catalog.TryGetValue(RtlKey, out string? flag) && flag.Equals("true", StringComparison.OrdinalIgnoreCase));

        return new GridKrafterText(language, culture ?? CultureInfo.InvariantCulture, rtl, chain, IsCatalogText);
    }

    /// <inheritdoc/>
    public bool IsCatalogText(string? text, string? key)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(key))
        {
            return false;
        }

        if (string.Equals(text, key, StringComparison.Ordinal))
        {
            return true;
        }

        string normalized = NormalizeKey(key);
        if (!string.Equals(normalized, key, StringComparison.Ordinal) && string.Equals(text, normalized, StringComparison.Ordinal))
        {
            return true;
        }

        foreach (var catalog in catalogs.Values)
        {
            if (catalog.TryGetValue(normalized, out string? value) && string.Equals(value, text, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static string CurrentTag()
    {
        string name = CultureInfo.CurrentUICulture.Name;
        return string.IsNullOrEmpty(name) ? "en" : name;
    }

    private static string LanguageOf(string tag)
    {
        int dash = tag.IndexOf('-');
        return dash < 0 ? tag : tag[..dash];
    }

    private static IEnumerable<string> FallbackTags(string tag)
    {
        HashSet<string> yielded = new(StringComparer.OrdinalIgnoreCase);
        if (yielded.Add(tag))
        {
            yield return tag;
        }

        int dash = tag.LastIndexOf('-');
        while (dash > 0)
        {
            string parent = tag[..dash];
            if (yielded.Add(parent))
            {
                yield return parent;
            }

            dash = parent.LastIndexOf('-');
        }

        if (yielded.Add("en"))
        {
            yield return "en";
        }
    }

    /// <summary>Null under invariant globalization, as in the custom elements build.</summary>
    private static CultureInfo? TryCulture(string tag)
    {
        try
        {
            return CultureInfo.GetCultureInfo(tag);
        }
        catch (CultureNotFoundException)
        {
            return null;
        }
    }

    private static bool IsLanguageTag(string tag) =>
        tag.Length is >= 2 and <= 16 && tag.All(c => char.IsAsciiLetterOrDigit(c) || c == '-');

    private static Dictionary<string, Dictionary<string, string>> LoadPacks()
    {
        Dictionary<string, Dictionary<string, string>> catalogs = new(StringComparer.OrdinalIgnoreCase);
        foreach (var type in BuiltInPacks)
        {
            if (Activator.CreateInstance(type) is ILanguagePack pack)
            {
                AddPack(catalogs, pack);
            }
        }

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.IsDynamic)
            {
                continue;
            }

            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException exception)
            {
                types = exception.Types.Where(type => type is not null).Cast<Type>().ToArray();
            }
            catch (Exception)
            {
                continue;
            }

            foreach (var type in types)
            {
                if (assembly == typeof(GridKrafterStrings).Assembly
                    || type.GetCustomAttribute<LocalizePackAttribute>(inherit: false) is null
                    || Activator.CreateInstance(type) is not ILanguagePack pack)
                {
                    continue;
                }

                AddPack(catalogs, pack);
            }
        }

        return catalogs;
    }

    private static void AddPack(Dictionary<string, Dictionary<string, string>> catalogs, ILanguagePack pack)
    {
        if (pack.LocalizedStrings is null)
        {
            return;
        }

        string tag = string.IsNullOrEmpty(pack.CultureCode) ? "en" : pack.CultureCode;
        if (!catalogs.TryGetValue(tag, out var target))
        {
            target = new Dictionary<string, string>(StringComparer.Ordinal);
            catalogs[tag] = target;
        }

        foreach (var (key, value) in pack.LocalizedStrings)
        {
            if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
            {
                target[key] = value;
            }
        }
    }

    private void LoadDirectory(string? directory)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
        {
            return;
        }

        foreach (string file in Directory.EnumerateFiles(directory, "*.json"))
        {
            string tag = Path.GetFileNameWithoutExtension(file);
            if (!IsLanguageTag(tag))
            {
                continue;
            }

            try
            {
                using var stream = File.OpenRead(file);
                Merge(tag, stream);
            }
            catch (IOException)
            {
                // A file the host is still writing shouldn't take the dashboard down.
            }
            catch (JsonException)
            {
                // One broken catalog is skipped; its keys keep their built-in or English text.
            }
        }
    }

    /// <summary>Later catalogs win, so a host's files overlay the built-in ones.</summary>
    private void Merge(string tag, Stream stream)
    {
        if (JsonNode.Parse(stream) is not JsonObject parsed)
        {
            return;
        }

        if (!catalogs.TryGetValue(tag, out var target))
        {
            target = new Dictionary<string, string>(StringComparer.Ordinal);
            catalogs[tag] = target;
        }

        foreach (var (key, node) in parsed)
        {
            if (string.IsNullOrEmpty(key) || key.StartsWith('@') || node is not JsonValue value || !value.TryGetValue(out string? text) || text.Length == 0)
            {
                if (key == RtlKey && node is JsonValue flag && flag.TryGetValue(out string? rtl))
                {
                    target[RtlKey] = rtl;
                }

                continue;
            }

            target[NormalizeKey(key)] = text;
        }
    }

    /// <summary>Turns <c>widget.collapse</c> or <c>Widget.Collapse</c> into <c>GridKrafter/Widget.Collapse</c>.</summary>
    internal static string NormalizeKey(string key)
    {
        if (key.StartsWith(GridKrafterStrings.Prefix, StringComparison.Ordinal))
        {
            return key;
        }

        if (!key.Contains('.'))
        {
            return key;
        }

        string pascal = string.Join('.', key.Split('.').Select(static part =>
            part.Length == 0 ? part : char.ToUpperInvariant(part[0]) + part[1..]));
        return GridKrafterStrings.Prefix + pascal;
    }

    private void RebuildLanguages() =>
        Languages = [.. catalogs.Keys
            .Where(tag => !string.IsNullOrEmpty(tag))
            .OrderBy(tag => tag.Equals("en", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenBy(NativeName, StringComparer.OrdinalIgnoreCase)
            .Select(tag => new GridKrafterLanguage(tag, NativeName(tag), IsRightToLeft(tag)))];

    private bool IsRightToLeft(string tag) =>
        TryCulture(tag)?.TextInfo.IsRightToLeft == true
        || RightToLeft.Contains(LanguageOf(tag), StringComparer.OrdinalIgnoreCase)
        || (catalogs.TryGetValue(tag, out var catalog)
            && catalog.TryGetValue(RtlKey, out string? flag)
            && flag.Equals("true", StringComparison.OrdinalIgnoreCase));

    private static string NativeName(string tag)
    {
        var culture = TryCulture(tag);
        return culture is not null && !string.Equals(culture.NativeName, culture.Name, StringComparison.Ordinal)
            ? culture.NativeName
            : ShippedName(tag);
    }

    private static string ShippedName(string tag) => tag switch
    {
        "en" => "English",
        "ar" => "العربية",
        "de-AT" => "Deutsch (Österreich)",
        "de-DE" => "Deutsch (Deutschland)",
        "es-ES" => "español (España)",
        "es-MX" => "español (México)",
        "fr-CA" => "français (Canada)",
        "fr-FR" => "français (France)",
        "he" => "עברית",
        "hi" => "हिन्दी",
        "id" => "Indonesia",
        "it" => "italiano",
        "ja" => "日本語",
        "ko" => "한국어",
        "nl" => "Nederlands",
        "pl" => "polski",
        "pt-BR" => "português (Brasil)",
        "pt-PT" => "português (Portugal)",
        "ru" => "русский",
        "sv" => "svenska",
        "tr" => "Türkçe",
        "vi" => "Tiếng Việt",
        "zh-Hans" => "中文（简体）",
        "zh-Hant" => "中文（繁體）",
        _ => tag,
    };
}