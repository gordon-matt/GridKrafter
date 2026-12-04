using System.Reflection;
using System.Text.RegularExpressions;
using Localize;

namespace GridKrafter.Tests;

public partial class GridKrafterLocaleCatalogTests
{
    public static TheoryData<string> Tags => [.. Packs().Keys.Where(tag => tag != "en")];

    [Theory]
    [MemberData(nameof(Tags))]
    public void Catalog_HasExactlyTheEnglishKeys(string tag)
    {
        static IEnumerable<string> Keys(Dictionary<string, string> catalog)
        {
            return catalog.Keys.Order(StringComparer.Ordinal);
        }

        Assert.Equal(Keys(Packs()["en"]), Keys(Packs()[tag]));
    }

    [Theory]
    [MemberData(nameof(Tags))]
    public void Catalog_KeepsPlaceholderOrder(string tag)
    {
        var english = Packs()["en"];
        var catalog = Packs()[tag];

        foreach (var (key, text) in english)
        {
            Assert.Equal(Placeholder().Matches(text).Select(match => match.Value), Placeholder().Matches(catalog[key]).Select(match => match.Value));
        }
    }

    [Fact]
    public void Catalog_UsesPascalCaseKeys()
    {
        Assert.Contains(GridKrafterStrings.Widget.Collapse, Packs()["en"].Keys);
        Assert.DoesNotContain(Packs()["en"].Keys, key => key.Contains("widget.", StringComparison.Ordinal));
    }

    [Fact]
    public void Catalog_CoversEveryPaletteColour()
    {
        var english = Packs()["en"];

        Assert.All(WidgetColors.Names, color =>
        {
            string key = GridKrafterLocaleCatalog.NormalizeKey("colors." + color);
            Assert.True(english.ContainsKey(key), color);
        });
    }

    [Fact]
    public void Resolve_FrenchCanada_UsesItsOwnPack()
    {
        var canada = GridKrafterLocaleCatalog.Shared.Resolve("fr-CA");
        var france = GridKrafterLocaleCatalog.Shared.Resolve("fr-FR");

        Assert.Equal("fr-CA", canada.Language);
        Assert.Equal("Fini", canada[GridKrafterStrings.Dashboard.Done]);
        Assert.Equal("Terminé", france[GridKrafterStrings.Dashboard.Done]);
    }

    [Fact]
    public void Resolve_UnknownTag_FallsBackToEnglish()
    {
        var text = GridKrafterLocaleCatalog.Shared.Resolve("xx");

        Assert.Equal("en", text.Language);
        Assert.Equal("Full screen", text[GridKrafterStrings.Widget.Fullscreen]);
    }

    [Fact]
    public void Resolve_OldKey_StillResolves() => Assert.Equal("Full screen", GridKrafterText.English["widget.fullscreen"]);

    [Fact]
    public void IsCatalogText_MatchesEveryLanguageOfTheKey()
    {
        var catalog = GridKrafterLocaleCatalog.Shared;

        Assert.True(catalog.IsCatalogText("Full screen", GridKrafterStrings.Widget.Fullscreen));
        Assert.True(catalog.IsCatalogText("Plein écran", GridKrafterStrings.Widget.Fullscreen));
        Assert.True(catalog.IsCatalogText(GridKrafterStrings.Widget.Fullscreen, GridKrafterStrings.Widget.Fullscreen));
        Assert.False(catalog.IsCatalogText("My chart", GridKrafterStrings.Widget.Fullscreen));
        Assert.False(catalog.IsCatalogText("Full screen", GridKrafterStrings.Widget.Collapse));
    }

    [Fact]
    public void Resolve_Arabic_IsRightToLeft()
    {
        Assert.True(GridKrafterLocaleCatalog.Shared.Resolve("ar").IsRightToLeft);
        Assert.True(GridKrafterLocaleCatalog.Shared.Resolve("he").IsRightToLeft);
        Assert.False(GridKrafterLocaleCatalog.Shared.Resolve("de-DE").IsRightToLeft);
    }

    [Fact]
    public void Format_FillsPlaceholders() => Assert.Equal("Delete “Sales”?", GridKrafterText.English.Format(GridKrafterStrings.Widget.DeleteTitle, "Sales"));

    [Fact]
    public void Get_UnknownKey_ReturnsKey() => Assert.Equal("no.such.key", GridKrafterText.English["no.such.key"]);

    [Fact]
    public void Languages_EnglishFirst()
    {
        Assert.Equal("en", GridKrafterLocaleCatalog.Shared.Languages[0].Tag);
        Assert.Contains(GridKrafterLocaleCatalog.Shared.Languages, language => language.Tag == "zh-Hans" && language.NativeName.Contains('中'));
        Assert.Equal(24, GridKrafterLocaleCatalog.Shared.Languages.Count);
    }

    private static Dictionary<string, Dictionary<string, string>> Packs()
    {
        Dictionary<string, Dictionary<string, string>> packs = new(StringComparer.OrdinalIgnoreCase);
        foreach (var type in typeof(GridKrafterStrings).Assembly.GetTypes())
        {
            if (type.GetCustomAttribute<LocalizePackAttribute>() is null
                || Activator.CreateInstance(type) is not ILanguagePack pack
                || pack.LocalizedStrings is null)
            {
                continue;
            }

            string tag = string.IsNullOrEmpty(pack.CultureCode) ? "en" : pack.CultureCode;
            packs[tag] = pack.LocalizedStrings.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        }

        return packs;
    }

    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex Placeholder();
}