/**
 * A polysyllabic function word keeps its primary stress in running text; a monosyllable still loses it.
 * De-accenting strips every `ˈ`, which left `before` with no stressed syllable (bᵻfɔːɹ) and read "befur".
 * Expectations are relational — the word's reading in context against its citation — and no IPA is typed.
 * Inputs are synthetic, apart from the reported sentence (a generic engineering line).
 */
import { describe, expect, test } from "vitest";

import { phonemize } from "../src/index.ts";

const POLY = [
    "about",
    "above",
    "across",
    "among",
    "amongst",
    "before",
    "behind",
    "below",
    "beneath",
    "beside",
    "between",
    "beyond",
    "over",
    "under",
    "upon",
    "whenever",
    "within",
    "without",
];

describe("en: polysyllabic function words keep their stress", () => {
    for (const lang of ["en", "en-GB", "en-IN"])
        for (const w of POLY)
            test(`${lang}: "${w}" mid-clause reads as its citation`, () => {
                // The probe word sits mid-clause with a stressed word on each side, so neither the
                // tonic rule nor a clause boundary can be what restores its stress.
                const words = phonemize(`the voltage ${w} each calculation`, lang).split(" ");
                expect(words[2]).toBe(phonemize(w, lang));
            });

    test("the reported sentence keeps the stress on before", () => {
        const words = phonemize("the supply voltage before each duty calculation", "en").split(" ");
        expect(words[3]).toBe(phonemize("before", "en"));
    });

    // The list still does its job for monosyllables.
    for (const w of ["for", "from", "in", "with"])
        test(`"${w}" mid-clause still loses its stress`, () => {
            const words = phonemize(`the voltage ${w} each calculation`, "en").split(" ");
            expect(words[2]).not.toContain("ˈ");
        });
});
