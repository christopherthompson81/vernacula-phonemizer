# en: electrical units and spelled/spaced temperature scales

## Run 1 — 2026-12-09 (what reads wrong, and is a bare ⟨A⟩/⟨V⟩ safe to claim?)

**Question.** Reported: "degrees C", mA, A, V, mV are not handled. What does each read as, and can a
one-letter capital ⟨A⟩ (also the article and a grade) be claimed after a number?

**Command.** `phonemize(…, "en")` probes on main, then an unbounded `grep -rIhoP` over the FLEURS transcript
tree, the UD English treebanks and `tools/corpus` + `data/languages/en` for number + `A`/`V`/`mA`/`mV`/
`kV`/`mAh`/`µA` and number + `degrees? [CFK]`, with 40 chars of context.

**Raw finding (main).**
- `25 degrees C` → *…dᵻɡɹˈiːz sˈiː* ("degrees see"); `40 degrees F` "degrees eff"; `25 deg C` *dˈɛɡ sˈiː*;
  `25° C` (spaced) "degrees see"; `25ºC` (U+00BA ordinal indicator) leaked raw *ºc*. Glued `25°C` was fine.
- `500 mA` *mˈɑː*; `50 mV` *mˈʌv*; `12 V` / `12V` "vee"; `2.5 kV` "kay vee"; `100 µA` *ə* (sign dropped);
  `20 A fuse` → *ə* (the article); `5 MA` *mˈɑː*.
- Corpora, ⟨A⟩ after a number: never a current in English text. `400 A.D.` (many languages' FLEURS),
  `9 A.M.`, list items `1 A select query` / `2 A crosstab query` (UD), glued codes `section 32A`,
  `Launch Pad 39A`, `District 8-4A`, `56A x 33A` (address), `15071 A Coruña` (postal code + place).
  Only a Lao row has `192 A` / `4,2A` as amps.
- ⟨V⟩ after a number: `500 V DC`, `1.5 V`, `1.2V`, `2.4V`, `100V`, `11000 V` — volts; the rest are non-English
  (`1000 V.C.` Afrikaans, Albanian coordinates `51 00 V`).
- `mAh`: `4500mAh`, `760 mAh`, `1510mAh`, `1440mAh` — all battery capacity. `kV`: `400 kV`, `110 kV`.
- Word readings: `milliamps` → *mˈɪɫjəmps* (bad); `milli amps` *mˈɪli ˈæmps*, `milliamp` *mˈɪliʲˌæmp*,
  `microamps`, `millivolts`, `kilovolts`, `microvolts` all read whole.

**Implication.** Add A, mA, µA/μA, mAh, V, mV, kV, µV/μV to UNITS; mA/mV case-exact (MA, MV are a degree /
state / ship prefix). ⟨A⟩ needs guards: glued, sentence-initial number, grade words, label noun before.
Add a DEGREE_SCALE rule for `degrees C`, `deg F`, `° C`, `ºC`. "amp(s)", not "ampere(s)".

## Run 2 — 2026-12-09 (does each guard do anything?)

**Command.** `test/english-electrical-units.test.ts` with each guard disabled in turn; normalizeEnglish on
dotted inputs with the `.letter` arm removed.

**Raw finding.**
- `letterUnitIsNotElectrical` returning false: 8 of 55 fail (`1 A select query`, `section 32A`, `room 4 A`,
  `3 A levels`, `3 A-levels`, `3 A's`, `a 34 A cup`, `rated 10A`).
- `mA`/`mV` dropped from CASE_EXACT: 2 fail (`5 MA`, `at 5 MV`).
- **Dead arm.** A "dot then letter after the unit" arm (for `A.D.`, `A.M.`, `V.C.`) changed nothing: the
  dotted-initialism pass runs first and has already made them `AD`/`AM`/`VC`. Removed from all three ports,
  and the matching `(?!\.\p{L})` from DEGREE_SCALE. The tests assert only that no unit is claimed there.

## Run 3 — 2026-12-09 (corpus diff)

**Command.** normalizeEnglish over 45,885 unique lines (FLEURS en_us all splits, UD English `# text`, mined
en.jsonc) on a HEAD worktree vs the fix; `diff`.

**Raw finding, first pass.** 5 rows moved: 3 fixes (`negative 20º C`, `negative 40 degrees C`,
`29 ºC … 24º C`) and 2 regressions:
- `Mixed A/ATeam 2` → "Mixed amps per ATeam" — the slash rule (6a3) resolves each side against UNITS, and
  ⟨A⟩ now resolves.
- `15071 A Coruña` → "15071 amps Coruña" — the Galician article before a place name.

**Fix.** The slash rule skips ⟨A⟩/⟨V⟩ as sides (`LETTER_UNITS`); ⟨A⟩ followed by a Title-case word is
declined (an all-caps `20 A DC` still reads).

**Raw finding, second pass.** 3 rows moved, all fixes; 0 regressions.

**Implication.** Ship. Not done: ⟨K⟩ / "degrees K" (`300 K` is a thousand as often), MW/mW (common in the
corpora — `90 MW`, `45MW`, `87 mW` — but outside this report), glued `2A` (declined; codes dominate).
Attributive use keeps the house plural (`a 20 A fuse` → "a twenty amps fuse"), as `a 5 km run` already does.
