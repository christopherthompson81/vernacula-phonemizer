/**
 * Electrical units and spelled/spaced temperature scales after a number read as their words. Ported from
 * test/english-electrical-units.test.ts. Expectations are relational; no IPA is typed. Inputs are synthetic.
 */
using Xunit;
using EnglishNormalize = Vernacula.Phonemizer.Languages.English.Normalize;

namespace Vernacula.Phonemizer.Tests;

public class EnglishElectricalUnitsTests
{
    public static IEnumerable<object[]> Reads()
    {
        var pairs = new[]
        {
            ("it was 25 degrees C today", "it was 25 degrees Celsius today"), ("it was 1 degree F", "it was 1 degree Fahrenheit"),
            ("set it to 30 degrees c", "set it to 30 degrees Celsius"), ("at 25° C", "at 25 degrees Celsius"),
            ("at 25ºC", "at 25 degrees Celsius"), ("at 25 deg F", "at 25 degrees Fahrenheit"),
            ("it draws 500 mA.", "it draws 500 milli amps."), ("1 mA", "1 milli amp"), ("a 20 A fuse", "a 20 amps fuse"),
            ("about 1 A", "about 1 amp"), ("a 20 A DC supply", "a 20 amps DC supply"), ("a 12 V battery", "a 12 volts battery"), ("a 12V supply", "a 12 volts supply"),
            ("about 3.3 V", "about 3.3 volts"), ("the signal is 50 mV", "the signal is 50 millivolts"),
            ("a 2.5 kV line", "a 2.5 kilovolts line"), ("draws 100 µA", "draws 100 microamps"),
            ("draws 100 μA", "draws 100 microamps"), ("about 5 μV", "about 5 microvolts"),
            ("a 5000mAh battery", "a 5000 milliamp hours battery"),
        };
        foreach (var lang in new[] { "en", "en-GB" })
            foreach (var (unit, word) in pairs) yield return new object[] { lang, unit, word };
    }

    [Theory]
    [MemberData(nameof(Reads))]
    public void AUnitReadsAsItsWord(string lang, string unit, string word) =>
        Assert.Equal(Phonemizer.Phonemize(word, lang), Phonemizer.Phonemize(unit, lang));

    [Theory]
    [InlineData("1 A select query")]
    [InlineData("section 32A")]
    [InlineData("room 4 A")]
    [InlineData("she has 3 A levels")]
    [InlineData("3 A-levels")]
    [InlineData("3 A's")]
    [InlineData("a 34 A cup")]
    [InlineData("rated 10A")]
    [InlineData("15071 A Coruña")]
    [InlineData("Mixed A/ATeam 2")]
    [InlineData("20 a day")]
    [InlineData("5 v 3")]
    [InlineData("5 MA")]
    [InlineData("at 5 MV")]
    [InlineData("90 degrees Celsius")]
    [InlineData("90 degrees, C is")]
    public void ANearMissIsLeftAsWritten(string kept) => Assert.Equal(kept, EnglishNormalize.NormalizeEnglish(kept));

    [Theory]
    [InlineData("9 A.M.")]
    [InlineData("400 A.D.")]
    [InlineData("90 degrees C.E.")]
    public void ADottedAbbreviationIsNotAUnit(string dotted) =>
        Assert.DoesNotMatch("amp|volt|Celsius|Fahrenheit", EnglishNormalize.NormalizeEnglish(dotted));

    // `+/-` and `+-` are the keyboard spellings of `±`; see test/english-electrical-units.test.ts.
    [Theory]
    [InlineData("+/-3 V", "plus or minus 3 volts")]
    [InlineData("+/- 3 V", "plus or minus 3 volts")]
    [InlineData("+ / - 3 V", "plus or minus 3 volts")]
    [InlineData("+-3V", "plus or minus 3 volts")]
    [InlineData("5 +/- 0.2 mm", "5 plus or minus 0.2 millimeters")]
    [InlineData("5+/-0.2", "5 plus or minus 0.2")]
    [InlineData("5 +- 0.2", "5 plus or minus 0.2")]
    [InlineData("(+/-5%)", "(plus or minus 5 percent)")]
    [InlineData("accurate to +/- one degree", "accurate to plus or minus one degree")]
    [InlineData("the +/- buttons", "the plus or minus buttons")]
    public void AsciiPlusMinusReads(string ascii, string read) =>
        Assert.Equal(read, EnglishNormalize.NormalizeEnglish(ascii));

    [Theory]
    [InlineData("+--+--+")]
    [InlineData("x +-- y")]
    [InlineData("a +- b")]
    public void AGluedPlusDashWithoutANumberIsLeft(string kept) =>
        Assert.Equal(kept, EnglishNormalize.NormalizeEnglish(kept));
}
