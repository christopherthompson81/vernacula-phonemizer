/**
 * A polysyllabic function word keeps its primary stress in running text; a monosyllable still loses it.
 * Ported from test/english-polysyllabic-function-words.test.ts. Relational; no IPA is typed. Inputs are synthetic.
 */
using Xunit;

namespace Vernacula.Phonemizer.Tests;

public class EnglishPolysyllabicFunctionWordTests
{
    private static readonly string[] Poly =
    {
        "about", "above", "across", "among", "amongst", "before", "behind", "below", "beneath", "beside",
        "between", "beyond", "over", "under", "upon", "whenever", "within", "without",
    };

    public static IEnumerable<object[]> Cases()
    {
        foreach (var lang in new[] { "en", "en-GB", "en-IN" })
            foreach (var w in Poly) yield return new object[] { lang, w };
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MidClauseReadsAsItsCitation(string lang, string w)
    {
        var words = Phonemizer.Phonemize($"the voltage {w} each calculation", lang).Split(' ');
        Assert.Equal(Phonemizer.Phonemize(w, lang), words[2]);
    }

    [Theory]
    [InlineData("for")]
    [InlineData("from")]
    [InlineData("in")]
    [InlineData("with")]
    public void AMonosyllableStillLosesItsStress(string w)
    {
        var words = Phonemizer.Phonemize($"the voltage {w} each calculation", "en").Split(' ');
        Assert.DoesNotContain("ˈ", words[2]);
    }
}
