/**
 * The Latinate `bi-` prefix reads /baɪ/, as `buy` does. Ported from test/english-bi-prefix.test.ts.
 * Relational; no IPA is typed. `bituminous` is pinned the other way (its reduced vowel is deliberate).
 */
using Xunit;

namespace Vernacula.Phonemizer.Tests;

public class EnglishBiPrefixTests
{
    private static readonly string[] Bi =
    {
        "bidirectional", "bidirectionally", "bidirectionality", "bicoastal", "bifurcate", "bifurcated",
        "bifurcation", "biphenyl", "biphenyls",
    };

    private static string Bare(string s) => s.Replace("ˈ", "").Replace("ˌ", "");

    public static IEnumerable<object[]> Cases()
    {
        foreach (var lang in new[] { "en", "en-GB", "en-IN" })
            foreach (var w in Bi) yield return new object[] { lang, w };
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void OpensLikeBuy(string lang, string w) =>
        Assert.StartsWith(Bare(Phonemizer.Phonemize("buy", lang)), Bare(Phonemizer.Phonemize(w, lang)), StringComparison.Ordinal);

    [Theory]
    [InlineData("en")]
    [InlineData("en-GB")]
    [InlineData("en-IN")]
    public void BituminousKeepsItsReducedVowel(string lang) =>
        Assert.False(Bare(Phonemizer.Phonemize("bituminous", lang)).StartsWith(Bare(Phonemizer.Phonemize("buy", lang)), StringComparison.Ordinal));
}
