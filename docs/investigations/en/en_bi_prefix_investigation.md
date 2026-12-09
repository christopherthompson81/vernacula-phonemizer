# en: the `bi-` prefix read with KIT ("bid-directional")

## Run 1 — 2026-12-09 (where the short i comes from, and how far it reaches)

**Question.** Reported: `bidirectional` uses a short I; it should be the long I of "two". Lexicon or rule?

**Command.** `phonemize` probes (en / en-GB / en-IN); misaki 0.9.4 on the same words; `grep` the dict and
accent lexicon; a sweep of every `g2p-dict.tsv` row spelled `bi…` with an upstream `B IH` against misaki's
`us_gold.json`, keeping those gold reads as `bI…`.

**Raw finding.**
- `bidirectional` → bˌɪd̬ɚˈɛkʃə̆nɫ̩; misaki bˌIdəɹˈɛkʃᵊnᵊl. Neighbours already right: bilingual baᶦlˈɪŋɡwɫ̩,
  biweekly, bilateral, bimonthly, bipolar, biannual.
- Source: the CMUdict row `bidirectional B IH1 D ER0 EH1 K SH AH0 N AH0 L`, carried into accent-lexicon.tsv.
- Sweep: 6 rows. Fixed: bidirectional, bicoastal, bifurcate, bifurcation, biphenyl (whose upstream stress was
  also on `bi-`; gold bˌIfˈɛnᵊl). Not fixed: `bituminous` — gold bItˈumənəs, but dictionaries list the
  reduced vowel first, so it is variation, not an error.
- **The sweep was not enough.** Gold lacks inflected forms: `bifurcated` and `biphenyls` are their own dict
  rows with the same error, found only by grepping each family's prefix. `bidirectionality` is not in the dict
  at all and read bˌɪd̬ɚ… through the n-gram.

**Implication.** Correct 7 dict rows (phone counts unchanged, so the offset tables still hold), add
`bidirectionality` on the `functionality` pattern, curate all 8, rebuild the lexicon.

## Run 2 — 2026-12-09 (the edit, and the curation gate)

**Command.** `en_rebuild_lexicon.mts --write --add-missing`; `test/en-curation-gap.test.ts`,
`test/en-index-tables-point-at-what-they-claim.test.ts`; `<scratchpad>/held.mts` (decompose each word with its
own row held out).

**Raw finding.**
- Rebuild: 7 rows changed + 1 added, exactly the edited set. curated.tsv: insertions only.
- Curation gate failed on `bidirectional`: held out, the n-gram returns the upstream row verbatim (memorised).
- Held-out decodes: B IH for bidirectional, bidirectionality, bicoastal, bifurcation, biphenyl; AY for
  bifurcate (n-gram) and for bifurcated / biphenyls (morph path, from the now-corrected stems).
- **Self-correction:** the first KNOWN_GAPS comment I wrote said "all seven mis-decode". Checked before
  shipping: false — three are rescued. Rewritten with the per-word result.
- Added to KNOWN_GAPS with the reason, NOT claimed to close on a retrain: initial ⟨bi⟩ + consonant is /bɪ/
  far more often (bid, bill, bitter), so there is no majority to learn from.
- **Dead end:** `prettier --write` on en-curation-gap.test.ts reformatted 160 unrelated lines (the file is not
  prettier-clean on main). Reverted; entry re-applied by hand.
- New test `test/english-bi-prefix.test.ts`: with the old dict + lexicon restored, 28 of 31 fail; the 3 that
  pass are the `bituminous` pins.
