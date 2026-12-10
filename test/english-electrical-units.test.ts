/**
 * Electrical units and spelled/spaced temperature scales after a number read as their words. Expectations
 * are relational: each input reads like the spelled-out form, and the near-misses (⟨A⟩ as an article, a
 * grade, an era or a code; case-folded `MA`/`MV`) are left as written. No IPA is typed. Inputs are synthetic.
 */
import { describe, expect, test } from "vitest";

import { phonemize } from "../src/index.ts";
import { normalizeEnglish } from "../src/languages/english/normalize.ts";

describe("en: electrical units and temperature scales", () => {
    const read: [string, string][] = [
        ["it was 25 degrees C today", "it was 25 degrees Celsius today"],
        ["it was 1 degree F", "it was 1 degree Fahrenheit"],
        ["set it to 30 degrees c", "set it to 30 degrees Celsius"],
        ["at 25° C", "at 25 degrees Celsius"],
        ["at 25ºC", "at 25 degrees Celsius"],
        ["at 25 deg F", "at 25 degrees Fahrenheit"],
        ["it draws 500 mA.", "it draws 500 milli amps."],
        ["1 mA", "1 milli amp"],
        ["a 20 A fuse", "a 20 amps fuse"],
        ["about 1 A", "about 1 amp"],
        ["a 20 A DC supply", "a 20 amps DC supply"],
        ["a 12 V battery", "a 12 volts battery"],
        ["a 12V supply", "a 12 volts supply"],
        ["about 3.3 V", "about 3.3 volts"],
        ["the signal is 50 mV", "the signal is 50 millivolts"],
        ["a 2.5 kV line", "a 2.5 kilovolts line"],
        ["draws 100 µA", "draws 100 microamps"],
        ["draws 100 μA", "draws 100 microamps"],
        ["about 5 μV", "about 5 microvolts"],
        ["a 5000mAh battery", "a 5000 milliamp hours battery"],
    ];
    for (const lang of ["en", "en-GB"])
        for (const [unit, word] of read)
            test(`${lang}: ${unit} reads as ${word}`, () => expect(phonemize(unit, lang)).toBe(phonemize(word, lang)));

    for (const kept of [
        "1 A select query",
        "section 32A",
        "room 4 A",
        "she has 3 A levels",
        "3 A-levels",
        "3 A's",
        "a 34 A cup",
        "rated 10A",
        "15071 A Coruña",
        "Mixed A/ATeam 2",
        "20 a day",
        "5 v 3",
        "5 MA",
        "at 5 MV",
        "90 degrees Celsius",
        "90 degrees, C is",
    ])
        test(`left as written: ${kept}`, () => expect(normalizeEnglish(kept)).toBe(kept));

    // A dotted abbreviation is spelled by a later pass, so these assert only that no unit was claimed.
    for (const dotted of ["9 A.M.", "400 A.D.", "90 degrees C.E."])
        test(`not a unit: ${dotted}`, () =>
            expect(normalizeEnglish(dotted)).not.toMatch(/amp|volt|Celsius|Fahrenheit/));
});

// `+/-` and `+-` are the keyboard spellings of `±`, and in a datasheet the commoner ones: "+/-3 V" passed
// through untouched while "±3 V" read. The glued `+-` is number-gated because it is also a table border.
describe("ASCII plus-or-minus", () => {
    for (const [ascii, read] of [
        ["+/-3 V", "plus or minus 3 volts"],
        ["+/- 3 V", "plus or minus 3 volts"],
        ["+ / - 3 V", "plus or minus 3 volts"],
        ["+-3V", "plus or minus 3 volts"],
        ["5 +/- 0.2 mm", "5 plus or minus 0.2 millimeters"],
        ["5+/-0.2", "5 plus or minus 0.2"],
        ["5 +- 0.2", "5 plus or minus 0.2"],
        ["(+/-5%)", "(plus or minus 5 percent)"],
        ["accurate to +/- one degree", "accurate to plus or minus one degree"],
        ["the +/- buttons", "the plus or minus buttons"],
    ] as const)
        test(`${ascii} reads as ${read}`, () => expect(normalizeEnglish(ascii)).toBe(read));
    for (const kept of ["+--+--+", "x +-- y", "a +- b"])
        test(`left as written: ${kept}`, () => expect(normalizeEnglish(kept)).toBe(kept));
});
