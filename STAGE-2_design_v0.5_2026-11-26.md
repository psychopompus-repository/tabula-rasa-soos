# World OS, stage 2a, design v0.5: feedback from above that predicts change

**Recorded 2026-11-26, 16:30 UTC, before any v0.5 code.**

**What this version is.** It changes **one term**: the prediction from above, in step 6 of v0.3 §3. It then re-registers the checks and the predictions. Everything else in v0.4 stays in force:
- the absolute kernel;
- the sign set by history;
- sum against max;
- the streams;
- the arms;
- the measures.

v0.4 and its run log are kept unchanged.

**What it was designed after, disclosed.** It comes after v0.4's checks of 16:02 UTC, in which T2 failed, and after the diagnosis of 16:04 UTC. So this fix is driven by a test, and it says so.
- **What it may not do:** move any threshold, or touch anything the diagnosis did not point at.
- **What has been seen:** the T1b and T5 results under v0.4. Where a prediction below has, in effect, already been seen, it is marked.

---

## 1. The flaw, and the fix

**The flaw.** In v0.3 §3 step 6, the prediction from above was

  p^top_i = Êᵢ(t) − āᵢ, with Êᵢ(t) = Σⱼ Mᵢⱼ aⱼ(t−1) / (Σⱼ Mᵢⱼ + 10⁻⁹).

It is compared with rᵢ = aᵢ − āᵢ, which is a **change**. But Êᵢ is an expected **level**, averaged over every partner i has ever had.
- **Its average is normalized.** Most of i's past partners are absent in any one scene, so Êᵢ sits well below aᵢ.
- **So p^top keeps predicting a fall** that does not come, and the error never settles.

This is the pareidolia problem of v0.4, appearing a second time: a normalized average that has to put its weight somewhere.
- **Under the v0.3 law** it was invisible, because every active concept saturated at a ≈ 1.
- **Under v0.4** it is the 62 % that stays in T2. Without the feedback from above, the error falls to 6 %.

**The fix.** The prediction from above predicts the change in what long-term memory expects:

  p^top_i(t) = Êᵢ(t) − Êᵢ(t−1).

**Why this form:**
- **It is the same kind of quantity as rᵢ,** a change.
- **Any steady bias in Êᵢ cancels.** It does not matter that memory's expected level is too low, only whether it is expected to rise or fall.
- **It is still a real prediction.** When an object arrives, memory expects its partner sound to rise, before or as it does, and that is what the feedback from above is for.
- **In a fixed scene,** p^top goes to 0 as the field settles.

**The error** is unchanged in form: in FB+, eᵢ = rᵢ − 0.5 p^side_i − 0.5 p^top_i.

**Fixed now, so that no coder has to guess:**
- **Ê is computed for every live concept each step,** from M before that step's update of M and from a(t−1), and stored as Êᵢ(t−1) for the next step. The small change in M between two steps (rate 0.01) is ignored.
- **A concept's first step:** p^top = 0, because it has no earlier expectation. This covers a concept just created and a node just made.
- **In imagination,** the stored Ê(t−1) starts as the Ê of the first imagined step, so p^top = 0 on that step. After that, it is updated inside imagination's own copy and never written back.
- **Excluded concepts** (a candidate under test) take no part in Ê, exactly as in v0.3.
- **CTRL keeps v0.3's old p^top,** so that CTRL stays the v0.3 law and T1a stays a regression check.
- **The imagination drive** of v0.3 §4 is unchanged. Imagined input is still the level Êᵢ, because there it is an input, not a prediction of change.

---

## 2. Checks (all must pass before any scored run)

All six v0.4 checks are rerun on the v0.5 code, unchanged in definition and threshold:

| Check | What it tests |
|---|---|
| **T1a** | CTRL reproduces v0.3's cluster counts |
| **T1b** | at least 4 clusters with 20 or more of the 28 pattern concepts, in 9/10 |
| **T5** | the sign learns partners and objects, in 9/10 |
| **T2** | the retina's test, below 10 %, with the SUM-FB+ law |
| **T3** | determinism, with the SUM-FB+ law |
| **T4** | the metaphor measure |

**A seventh, T2−,** is added as a control. It is T2 with SUM-FB−, under the same < 10 % bar. It shows that the field without feedback from above settles, independently of the fix.
- The diagnosis already saw 6.3 % under v0.4. v0.5 does not touch FB−, so this check is a known pass, recorded here only so that the pair (T2, T2−) is read together.

---

## 3. Arms and measures

These are as in v0.4 §3: CTRL-FB+, SUM-FB+, SUM-FB− and MAX-FB+, 10 seeds each (0–9), 50 000 steps. CTRL keeps v0.3's p^top; the three v0.4 arms use the new one. Outputs go to `results\stage2a-v05\`.

---

## 4. Predictions by Milo's Claude (recorded 2026-11-26, 16:30 UTC, before any v0.5 code)

These are mine (Claude's). They replace v0.4's, which were not scored, because no v0.4 arm was run. The thresholds are v0.4's, unchanged.

- **G1, no collapse.**
  - SUM-FB+ and MAX-FB+ each end with at least 4 clusters, in at least 8/10 seeds;
  - CTRL-FB+ ends with at most 2, in at least 8/10.

  *High for SUM, medium for MAX.*
  - **Not blind, disclosed.** v0.4's T1b already showed SUM-FB+ at 12–20 clusters on seeds 100–109, and the CTRL collapse is T1a. Only MAX is still unseen. The SUM and CTRL parts of G1 are kept for completeness, and should not be counted as evidence.
- **G2, pairs bind without a caregiver.** In SUM-FB+, at least 6 of the 8 pairs are bound, in at least 7/10 seeds. *Low-medium.*
  - "Bound" means sharing a node, so it needs consolidation to make nodes. Nothing in v0.4's checks showed whether nodes form.
- **G3, the pile-up.** MAX-FB+ ends with more clusters than SUM-FB+, in at least 6/10 paired seeds. *Low.*
- **G4, feedback from above reduces the error.** The mean E_t is lower in SUM-FB+ than in SUM-FB−, in at least 8/10 paired seeds. *Low-medium, and lowered from v0.4's "medium".*
  - The diagnosis showed the old p^top doubling the error (1.06 against 0.58 before freezing).
  - The new p^top predicts only changes, and most steps of a 50-step scene have none.
  - So the gain, if any, comes only at scene changes, and it has to outweigh the noise that p^top adds.
- **Q10, the metaphor by structure alone,** on SUM-FB+:
  - **the alignment:** the minimizing map for d(A → B) is dihedral, in at least 6/10 seeds;
  - **the control:** min d(A → B) < min d(A → C), in at least 7/10.

  *Low.*
- **F4** is reported descriptively.

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

---

## 5. What is built in, and the holes

Everything in v0.4 §5 still holds. In addition:
- **The new p^top is one step of memory's expectation.** It anticipates only what M can carry from one step to the next: co-occurrence and one-step succession. Longer anticipation is not in 2a.
- **A first step of zero** means that a brand-new concept gets no prediction from above. This is the same first-encounter hole as in v0.4.
- **If T2 passes now,** that says the error settles, not that the feedback from above is useful. G4 is the test of usefulness.

---

## 6. Records and order of work

1. **Code:** `src\WorldOS2a5.cs`, a copy of `WorldOS2a4.cs` with the one term changed and T2− added. `WorldOS2a4.cs` stays unchanged as the record.
2. **The scripts:**
   - `run\run-2a-v05-checks.ps1`, with `-Smoke` repeating the CTRL fingerprint regression against v0.3;
   - `run\run-2a-v05.ps1`.
3. **Long runs** are started as detached processes, so that they survive the end of a session.
4. **The order:** the checks first. If any fails, it is reported, and no arm is run. Then the arms and their scoring, then the run log below. Nothing above the run log is changed after any v0.5 run.

## Run log (appended; nothing above it changed)

**2026-11-26, 16:30 UTC: code written, as in §6.** `src\WorldOS2a5.cs` is `WorldOS2a4.cs` with:
- the one term changed;
- T2− added;
- the labels changed.

The scripts are `run\run-2a-v05-checks.ps1` and `run\run-2a-v05.ps1`.

**16:30 UTC: smoke test** (`results\stage2a-v05\smoke.txt`). A code test only, with no check and no scoring. Three fingerprint regressions over 3 000 steps at seed 3:

| Comparison | Fingerprints | Result |
|---|---|---|
| CTRL on v0.3's streams against v0.3 | A272D08720648BF1 in both | identical |
| SUM-FB− against v0.4 | 53A514383BDF2AE3 in both | identical, as it must be, since the term acts only with feedback from above |
| SUM-FB+ against v0.4 | B9E62B6856DB8C6B and 70DA7B393F09FC72 | different, as expected |

**16:30 UTC: checks started** as a detached process.

**2026-11-26, 16:51 UTC: checks** (`results\stage2a-v05\checks.txt`; 1 230 s). **8 pass, 1 fail.**

| Check | Result | Detail |
|---|---|---|
| **T2** | **pass, the fix works** | with the scene fixed and the focus frozen, SUM-FB+'s error falls to 6.45 % of its earlier level, against 61.6 % in v0.4 |
| **T1a, T1b, T3, T4a–c** | pass | T1b gives 12–20 clusters, almost the same as v0.4 |
| **T5** | pass, 9/10 | identical to v0.4 |
| **T2−, the control** | **fail** | SUM-FB− falls to 11.71 %, against a bar of 10 % |

**My error about T2−.** §2 called T2− "a known pass". It was not: the diagnosis's 6.3 % came from a different run.
- **The diagnosis** ran FB− on arm 1's streams.
- **T2−** runs it on the SUM-FB− arm's own streams (arm 2).

**What the T2− numbers say.** After freezing, the two arms are left with the same error: 0.0361 for FB+ and 0.0361 for FB−. What differs is the level before freezing: 0.56 for FB+ and 0.31 for FB−. So T2− fails because FB−'s error is already lower before the freeze, not because its error fails to settle.
- **Disclosed, as a sign about G4:** in this one seed, over 5 000 steps, the error is lower *without* the feedback from above. That runs against G4, which has not been scored.

**Consequence.** By §2 and §6, every check must pass before any scored run, so **no arm is run.**
- **The failing check tests no v0.5 change.** The FB− path is byte-identical to v0.4 (smoke test).
- **I will not redefine T2− after seeing it fail.** Whether to run the arms anyway, and log the departure, or to hold, is Milo's decision.

**2026-11-26, 16:58 UTC: a departure from §6, on Milo's decision.**
- **His words:** "Run them, log it."
- **What is done:** the scored arms are run although the control check T2− failed.
- **What stays as frozen:** T2− is not redefined, and nothing above is changed. The thresholds in §4 are unchanged, and the scoring code was written before any v0.5 run.
- **How to read the results:** every scored result below should be read with this departure in mind.

**2026-11-26, 16:58–17:43 UTC: the 40 scored arms, and their scoring** (`results\stage2a-v05\runs.txt`, `verdicts.txt`). **2 pass, 4 fail.**

| Prediction | Result | Detail |
|---|---|---|
| **G1, no collapse** | **pass** | SUM ≥ 4 clusters in 10/10 (15–23) and MAX in 10/10 (15–22); CTRL ≤ 2 in 8/10. CTRL had 1 cluster in all 10 seeds, but 2 seeds had fewer than 20 live pattern concepts, so they count as failures. As disclosed, only the MAX part was blind. |
| **G2, pairs bind** | **fail**, 3/10 | pairs bound in SUM-FB+: 5, 3, 6, 8, 6, 5, 5, 3, 4, 5 |
| **G3, the pile-up** | **fail**, 2/10 | MAX ends with *fewer* clusters than SUM in most seeds. The pile-up that MAX was meant to avoid does not show in this world. |
| **G4, feedback from above** | **fail**, 7/10 | the bar was 8/10 |
| **Q10, alignment** | **pass as scored**, 8/10 | see the tie diagnosis below before reading anything into this |
| **Q10, control** | **fail**, 3/10 | 2 of the 10 seeds lacked a domain C concept, so d(A → C) was NaN and they count as failures |

- **F4 (descriptive):** in SUM-FB+, 15–63 % of the candidates were deleted unconsolidated.
- **Not predicted, but seen:** in 29 of the 30 runs under the v0.4 law, all 8 partner pairs have S > 0 and all 28 object pairs have S < 0. The exception is SUM-FB− seed 5, with 6 of 8 pairs positive.

**17:51 UTC: a diagnosis of Q10's ties,** for the record only. It is not scoring, and the verdicts stand as scored (`run\run-2a-v05-q10-ties.ps1` with `run\Q10Ties.cs`; `results\stage2a-v05\q10-ties.txt`). It reruns the 10 SUM-FB+ arms deterministically, and every d it gives matches the scored run.

| Seeds | What decided the "best map" |
|---|---|
| 1, 2, 3, 4, 8, 9 | all 24 maps tie |
| 0 | 12 maps tie |
| 7 | 2 maps tie, because W_A and W_B are both uniform |
| 5, 6 | a unique minimum (seed 5), or 4 tied maps with a non-dihedral one first (seed 6); neither chosen map is dihedral |

1. **The Q10 alignment "pass" is entirely the tie rule.** In every one of the 8 passing seeds, the minimum was a tie, and the rule (Amendment 1: the first map in lexicographic order) picks 0123, the identity, which is dihedral. **No seed has a unique dihedral best map.** The tie rule favours the identity, so it favours a pass. That is a flaw in the measure, found only now, and it is declared.
2. **Why the ties happen: the rings do not survive as geometry.**
   - **Ring B** ends with W_B uniform (1/3 everywhere) in 7 of 10 seeds, meaning its four concepts sit at one point.
   - **Ring A** usually splits into two pairs (a one-hot W_A), or also collapses to a point.

   The sign does carry the ring (§1.2 of v0.4), but the law has **no preferred distance.** Attraction between neighbours grows as they come closer, and nothing stops it at a spacing, so neighbours merge. Then, through the chain of neighbours, the whole ring merges. A geometry that can hold a ring needs short-range repulsion, or an equilibrium distance. That is a lead for the next version, not a change made here. The sign learns the world. What does not follow, in most seeds, is binding into shared nodes.
