# en: polysyllabic function words lose their only stress ("befur")

## Run 1 — 2026-12-09 (where "befur" comes from)

**Question.** Reported by ear: `before` sounds like "befur" rather than "befOr" — in the reported sentence, an
engineering-spec line, "the supply voltage before each duty calculation". Is it the vowel, or something else?

**Command.** `phonemize` in en / en-GB / en-IN on `before` alone and in context; misaki 0.9.4 (Kokoro's own
G2P, `/mnt/data/misaki-venv`) on the same strings.

**Raw finding.**
- The vowel is never wrong: `before` → bᵻfˈɔːɹ (en), bᵻfˈɔː (en-GB), bɪfˈɔːɾ (en-IN). No `ɝ` anywhere.
- In running text the stress mark goes: `before the war` → bᵻfɔːɹ ðə …; the reported sentence →
  `… vˈoᶷɫtɪd͡ʒ bᵻfɔːɹ ˈiːt͡ʃ …`. Misaki on the same sentence: `… vˈOltɪʤ bəfˈɔɹ ˈiʧ …` — the ONLY
  difference in the sentence is that stress mark.
- Cause: `before` is in `unstressedWords` (english.jsonc), and the de-accent pass (english.ts) strips every
  `ˈ` from a listed word. For a monosyllable that is the intended weak form; for a disyllable it leaves a word
  with NO stressed syllable, which Kokoro renders reduced — the full ɔːɹ heard as "fur".
- The list has been unchanged since the native-English landing (67d5d289); no investigation measured it.

## Run 2 — 2026-12-09 (does misaki keep stress on all of them, in context?)

**Command.** `<scratchpad>/poly.mts` lists `unstressedWords` entries whose citation has > 1 vowel nucleus.
`<scratchpad>/misaki_ctx.py`: for each, up to 40 corpus lines containing it (FLEURS en_us + UD English + mined
en, 45,885 lines), run misaki, classify the word's token as ˈ / ˌ / none.

**Raw finding.**
```
about 41/41 ˈ   above 40/40   across 40/40   among 39/39   amongst 18/18   before 40/40
behind 39/39    below 41/41   beneath 8/8    beside 20/20  between 41/41   beyond 41/41
over 40/40      under 41/41   upon 39/39     whenever 25/25 within 40/40   without 41/41
our      48/48 ˌ  (ˌWəɹ)
for  none 38, ˌ 2      from  none 41, ˌ 1        (monosyllable controls)
```
634/634 primary on the 18 polysyllables; the monosyllable controls are unstressed as the list intends. `our`
counted as 2 nuclei only because of the `aᶷɚ` glide notation; misaki gives it a SECONDARY, which is a
separate question and not changed here.

**Implication.** Remove the 18 polysyllables from `unstressedWords`. Data-only: the C# and Rust ports read
the same list. Expect golden churn wherever these words occur mid-clause.

## Run 3 — 2026-12-09 (the change, and what it moves)

**Command.** The 18 removed from `unstressedWords`; `npm run check:goldens`; `<scratchpad>/golddiff.mts`
(per stale row: does every changed token differ ONLY by gaining `ˈ`, and does the text hold one of the 18?).

**Raw finding.**
- Reported sentence after: `… vˈoᶷɫtɪd͡ʒ bᵻfˈɔːɹ ˈiːt͡ʃ …` — now identical to misaki at that slot. `for` mid-clause
  still `fɔːɹ`.
- check:goldens: en / en-GB / en-IN 35 stale each = 105. golddiff: exactly 105 rows are stress-gain-only on a
  listed word (about 45, without 30, before 12, across 9, under 6, upon 6, below 3, between 3). Its 57 "other"
  rows are a probe artifact — it called sync `phonemize`, the goldens are async (neural OOV), so names like
  `Daesh` / `Pago Pago` differ between the two paths on main too; check:goldens did not flag them.
- **Dead end:** `gen_parity_goldens.mts en en-GB en-IN` rewrote all of en-GB.tsv and left en-IN empty — variants
  are built by `gen_variant_golden.mts <base> <variant>` from en.tsv. Reverted and regenerated that way: 35
  rows per file, en verified stress-only token by token.
- Test with the old list restored: 55 of 59 fail (all 18 × 3 accents + the reported sentence); the 4
  monosyllable controls pass both ways.

**Gates.** npm run ci (7351, goldens fresh, package ok); C# 8134 full suite; parity 189 byte-identical;
trace-parity identical; Rust 383 + clippy clean.

**Not changed.** `our` (misaki: secondary ˌWəɹ, 48/48) — a different shape (secondary, not primary), left for
its own run.
