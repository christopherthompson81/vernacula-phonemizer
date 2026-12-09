/**
 * The Latinate `bi-` prefix reads /baɪ/ ("two"), as `buy` does. Upstream CMUdict gave these the KIT vowel —
 * `bidirectional` read "bid-directional". Relational: each word's opening must be `buy` in the same accent,
 * stress marks aside. No IPA is typed. `bituminous` is pinned the other way: its reduced first vowel is
 * deliberate (dictionaries list it first), so re-adding it to the fix must be a decision.
 */
import { describe, expect, test } from "vitest";

import { phonemize } from "../src/index.ts";

const BI = [
    "bidirectional",
    "bidirectionally",
    "bidirectionality",
    "bicoastal",
    "bifurcate",
    "bifurcated",
    "bifurcation",
    "biphenyl",
    "biphenyls",
];
const bare = (s: string): string => s.replace(/[ˈˌ]/gu, "");

describe("en: the bi- prefix is /baɪ/", () => {
    for (const lang of ["en", "en-GB", "en-IN"]) {
        for (const w of BI)
            test(`${lang}: ${w} opens like "buy"`, () =>
                expect(bare(phonemize(w, lang)).startsWith(bare(phonemize("buy", lang)))).toBe(true));
        test(`${lang}: bituminous keeps its reduced first vowel`, () =>
            expect(bare(phonemize("bituminous", lang)).startsWith(bare(phonemize("buy", lang)))).toBe(false));
    }
    test("in running text", () =>
        expect(
            bare(phonemize("a bidirectional link", "en"))
                .split(" ")[1]!
                .startsWith(bare(phonemize("buy", "en"))),
        ).toBe(true));
});
