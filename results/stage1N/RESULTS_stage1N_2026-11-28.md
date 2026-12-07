# World OS, stage 1N: results of the scored runs

**Date:** 2026-11-28. **Design:** `NESS-stage1N_design_v0.2_2026-11-28.md` (predictions §8, dated 04:57 UTC, before any 1N code).
**Runs:** 40 scored runs (N-A, N-B, N-C, N-A3 × seeds 0–9) plus the drive-only null (N-A, seed 0, μ = 0). Started 05:12 UTC, finished 06:15 UTC, 7 threads. Source SHA-256 FC2F1A15E037044D68787B038707045EA0AF7EE0061DADA9E26038034455B0BE (checks 5/5 on this exact source).
**Scoring:** `run\score-stage1N.ps1`, SHA-256 4CBFAEF87423BE5A3A70D0341356A8B54C62FC3C02D6A2F4ED70921EE4323BA2, written before any scored output and unchanged (hash rechecked before scoring). Output: `verdicts.txt`.

---

## 1. Verdicts

| | Prediction | Result | Verdict |
|---|---|---|---|
| H1 | Flux steady state (no extinction, late occupancy < 0.80, exhaustion ≥ 90 % of deaths) | 30/30 runs meet all three. Late occupancy peaks at 0.35–0.46. Exhaustion share 0.977–0.994 | **PASS** |
| H2 | N-A longer than stage 1 A (≥ 8/10); N-A3 shorter than N-A (≥ 8/10) | 9/10 and 10/10. N-A ends at 24.0–31.8, stage 1 A at 20.0–25.0, N-A3 at 20.0–24.0 | **PASS** |
| H3 | M > 0 in 40/40 | 40/40, M = 6.2–11.3 | **PASS** (by construction, as declared) |
| H4 | Tracking: b-fraction higher after H than after the L before it, ≥ 70 % of pairs, ≥ 8/10 seeds | 10/10 seeds, 97–100 % of pairs (68–88 pairs per seed) | **PASS** |
| H5 | The inherited gate erodes in N-C (< 0.5 executing, ≥ 7/10) | 10/10, gate_exec_share 0.00–0.04 at the end | **PASS** |
| H6 | The gate costs population: late occupancy N-B < N-A (≥ 9/10) | 10/10. N-B 0.30–0.37, N-A 0.40–0.42 | **PASS** |
| H7 | The context moves the population: N-A occupancy in H < in L (≥ 8/10) | **6/10.** The gaps are −0.012 to +0.014, in both directions | **FAIL** |

**Integrity:** ledger residual 0 in every round of every run. Minimum store 0, never negative. No extinctions. Deaths by errors ≈ 1.5 %, by the reaper ≈ 0.01 %.

---

## 2. H7: why it failed

H7 is a clean miss, and the null tells me what it means.

**Occupancy and income by context, after the start-up (rows 11 on).** This is a descriptive analysis, not scored, done after scoring: `run\analyze-stage1N-context.ps1` → `context-gaps.txt`.

| Run | Occupancy gap (H − L) | Income-per-cell gap (H − L) |
|---|---|---|
| **Null (μ = 0, no evolution)** | **−0.037** (0.330 against 0.367) | **+1.15** (11.32 against 10.17) |
| N-A, 10 seeds | −0.012 to +0.014 | −0.32 to +0.30 |
| N-C, 10 seeds | −0.023 to +0.020 | −0.46 to +0.53 |
| N-A3, 10 seeds | −0.012 to +0.012 | −0.30 to +0.27 |
| N-B, 10 seeds | −0.031 to +0.015 | −0.43 to +0.88 |

**What it shows:**
- **Without evolution, the context does move the population,** in the predicted direction. In H, the null holds about 10 % fewer cells, and each cell earns 11 % more. The mean-field model predicted 0.34 against 0.40; the null gives 0.33 against 0.37. So the measurement can see a context effect: the null is a positive control for it.
- **With evolution, the effect is gone in every arm.** The gaps are about as often positive as negative, and all 40 are smaller in size than the null's. The largest is N-B seed 3 (−0.031).
- **This is not because evolution made H cheap.** At the end, the dominant genomes still replicate about 1.4–2× more slowly in one context than in the other. For example, N-A seed 0 takes 58 time units in L and 114 in H. In the b-rich seeds the asymmetry flips: seed 7 takes 95 in L and 59 in H. Yet occupancy and income are the same in both contexts.
- **So my prediction's reasoning was wrong, not just its size.** I expected tracking (H4) to *narrow* the gap. Instead the evolved population **decouples** its size from the context's replication cost. Tracking alone does not explain it, since the replication-time asymmetry remains.

**What I don't know yet:** the mechanism. The mean-field model of §3 fits the no-evolution world (N-S4, and the null's direction), but it does not describe the evolved one. Plugging in the evolved genomes' measured costs, it predicts different occupancies in L and H, and they are not seen.

**Candidates to test, none established:**
- energy that is not spent on replication, and that evolution reallocates by context;
- a different binding constraint once genomes are short and cheap (the slice, or the endowment);
- a response slower than the dwell. Each dwell is about 43 lifespans, so this seems unlikely, but it is unmeasured.

**The null is one seed.** Its gap is larger than any of the 40 evolved runs', but a single null run is a pointer, not a result.

---

## 3. What else the runs show

- **Length neutrality is partial.**
  - The null keeps its genomes at 40.
  - N-A shortens to 24–32. That is less than stage 1 (20–25) and less than N-A3 (20–24), which behaves like stage 1.
  - So sharing by code length (S2) slows the shortening but does not stop it. The mean-field argument (replication length-neutral up to L ≈ 468) covers only part of what selects on length.
- **The world is maintenance-dominated, as designed.**
  - Upkeep is about 72 % of what is dissipated.
  - Mean lifespans are 203–225 rounds in N-A, against 200 in the model. They are 253–367 in N-B, where the gate slows replication, so organisms live longer and fewer fit.
- **M is large because τ_relax is tiny,** not because organisms live long.
  - τ_relax is 0.0–0.4 rounds: organisms live hand to mouth, with stores of about 100 quanta (one time unit).
  - The spread of M (6.2 to 11.3) is mostly the resolution of τ_relax. In the null, τ_relax is 0, so M is infinite.
  - **The readout saturates in this world.** H3 says nothing beyond "a source is needed", as was declared.
- **The b-fraction ends anywhere from 0.04 to 0.98,** depending on the seed. Tracking (H4) is a small rise in each H dwell on top of that, and it is almost perfectly consistent.
- **Stage 1's P5 replicates in the energy world.** In N-C the inherited gate disappears in every seed.

---

## 4. Built-ins and limits (unchanged from the design)

- **Built in:** the constants come from the mean-field model of the ancestor (§9, declared). Aging is built in. Child buffers do not collect energy.
- **Limits:** 10 seeds, one null seed, no space, no sensing, fixed δ, a one-generation sandbox.
- **No result above was used to change a prediction.** The 1 % plumbing numbers seen before the runs bear on H1, H2 and H6, and are disclosed in §9b of the design.

## 5. Welfare

Level 0, unchanged.
- **M (E6):** large, but for the trivial reason in §3.
- **Self-model:** not applicable.
- **Containment:** no breach; the confinement rule makes one impossible.
- **Records:** all state, results and records are kept.

---

**Correction (2026-12-06, found while drafting the article):** §2 says the dominant genomes replicate "about 1.4–2×" more slowly in one context. Across the ten N-A seeds the ratio is **1.17 to 1.97** (seed 8: 83 against 71; seed 3: 72 against 99). Read "1.2–2×". Nothing else changes.

**Correction 2 (2026-12-06, found while auditing the article): H7's mechanism is tracking, and the "1.2–2×" reading was misleading.** Descriptive, after scoring: `run/analyze-stage1N-tracking.sh` → `tracking.txt`.
- **Tracking is large, not small.** In N-A, the b-fraction rises by **0.17–0.27 on average per H dwell** (up to 0.96). §3's "a small rise" was wrong: I had looked at a single pair.
- **The population re-adapts to each context within the dwell.** Averaged over each context's own dwells, the median replication time in the current context is about the same in L and H: own-H / own-L = **0.85 to 1.23** (most near 1), against **1.95** in the no-evolution control.
- **The end-of-run snapshot misled.** §2's "the dominant genomes still replicate 1.2–2× more slowly in one context" compared tL and tH of the population present at the end. In 6 of 10 seeds that population was faster in the context *other* than the one it was in. In four of those six the last sample came 12–27 % of a mean dwell after a switch, and in the other two at 58 % and 69 %. So the snapshot often caught a population still adapted to the previous context.
- **The residual gaps follow the residual cost, seed by seed.** Spearman's ρ between the own-context cost ratio and the occupancy gap is **−0.915** (10 seeds). Where living in H stays costlier, H holds fewer cells, and vice versa.
- **So H7 failed because tracking closes the gap, not because something unknown decoupled population size from cost.** My prediction said tracking "narrows the gap"; it closes it. The verdict (FAIL, 6/10) stands as registered. This reading is post hoc and should be confirmed by a registered test (for example, the same worlds with tracking blocked).
