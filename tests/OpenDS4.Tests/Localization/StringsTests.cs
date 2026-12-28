using System.Collections;
using System.Globalization;
using OpenDS4.Localization;

namespace OpenDS4.Tests.Localization;

public class StringsTests
{
    [Fact]
    public void Portuguese_has_every_text() => Assert.Equal(NamesIn(CultureInfo.InvariantCulture), NamesIn(CultureInfo.GetCultureInfo("pt")));

    [Fact]
    public void Brazilian_windows_gets_portuguese() =>
        Assert.Equal("Desligar", Strings.ResourceManager.GetString(nameof(Strings.TurnOff), CultureInfo.GetCultureInfo("pt-BR")));

    private static IEnumerable<string> NamesIn(CultureInfo culture) => Strings.ResourceManager
        .GetResourceSet(culture, createIfNotExists: true, tryParents: false)!
        .Cast<DictionaryEntry>()
        .Select(entry => (string)entry.Key)
        .Order();
}
