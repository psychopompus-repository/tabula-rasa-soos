# World OS, stage 2a, design v0.7: a pull that reaches, and families that follow association

**Recorded 2026-11-27, 00:07 UTC, before any v0.7 code.**

**What this version is.** It changes two things in stage 2a:
1. **the reach of the field law:** the kernel's width σ, with the exclusion's range re-derived so that the preferred distance d\* stays where it was;
2. **the family rule:** a family must be held together by positive association, and must be the whole of it.

It keeps the metaphor read-out as it was, and withdraws my 19:16 UTC hypothesis about it (§3). It then re-registers the checks and the predictions. Everything else in v0.6 stays in force: the exclusion's strength β, the sign set by history, the feedback from above that predicts change, the streams, the arms, the linkage of 0.6 and the tie rule. v0.6 and its run log are kept unchanged.

**What it was designed after, disclosed.**
- v0.6's 40 scored arms (2026-11-26, 19:16 UTC);
- the G2 diagnosis (20:59–21:07 UTC), including the node trees at the end of each run in `results\stage2a-v06\diagnose-G2.txt`, read again for this design;
- the design calculations below (2026-11-27, 00:03 UTC, `run\calc-2a-v07-design.ps1` → `results\stage2a-v07\design-calcs.txt`). These are known mathematics (two-body and four-body force balances), not a world run. No world has been run under the v0.7 law.

So both changes answer results already seen, and this says so. Thresholds that carry over are kept as they were.

---

## 1. The reach of the pull (replaces σ in v0.6 §1)

**What was wrong** (the G2 diagnosis). A new concept starts at its first observation. Observations are unit vectors in ℝ¹⁶, so two unrelated ones, a partner pair among them, are born about √2 apart (0.95–1.84 in v0.6). With σ = 0.5 the kernel there is k = e^(−2d²) ≈ 0.02, and at 1.84 it is 0.001. Every pair born less than 1.5 apart came together (53/53); of those born 1.6 or more apart, 1 in 16 did. σ = 0.5 was set for the spacing at d\*, not for the distance at which concepts are born.

**The change.** σ = 1.0, and r₀ is re-derived so that 1/r₀² − 1/σ² keeps v0.6's value of 7.11:

  r₀ = 1/√(7.11 + 1/σ²) = **0.351**.

So d\*(t) = √(2 ln(β/t) / 7.11) is **unchanged for every t** (0.45 for partners, 0.46 for ring neighbours, 0.51 for domain C). β = 2 and η = 0.05 are unchanged, and so is the linkage of 0.6 derived from d\*. The exclusion is still short-ranged: at √2 it is 2·e^(−8.1) ≈ 0.0006.

**Why σ = 1.** It sets the kernel's scale to the scale at which concepts are born: 2σ² = 2 is the squared distance between two unrelated unit vectors. Then k = e^(−1) = 0.37 at the typical birth distance, and k ≥ 0.135 everywhere up to d = 2 (`design-calcs.txt`):

| Birth distance d | k, σ = 0.5 | k, σ = 1 |
|---|---|---|
| 0.95 | 0.16 | 0.64 |
| 1.41 | 0.019 | 0.37 |
| 1.60 | 0.006 | 0.28 |
| 1.84 | 0.001 | 0.18 |

**What it does, in isolation.** Two isolated concepts with t = 0.98, started 1.8 apart, come within 1 % of d\* after **52 co-active steps**, against 682 under σ = 0.5. A partner scene gives 50–64 co-active steps, so in isolation a pair is captured within about one of its scenes.

**What it does not settle.** In the world, the push from a concept that avoids o_k (t ≈ −0.98: v0.6's mean S between objects was −2.3 to −2.6) is exactly as strong as a partner's pull *at the same distance*, under either σ. The pull at 1.84 against a push at 1.41 is 0.33 against 0.51 under σ = 1, but 0.002 against 0.026 under σ = 0.5. So capture in the world rests on time and direction: a partner scene gives one consistent pull for 50–64 steps, a scene transition gives about 14 steps of pushes from up to 4 concepts in unrelated directions. G6 (§6) tests whether that is enough.

**One kernel, so more than motion changes.** k also sets the attention weights wᵢⱼ ∝ kᵢⱼuⱼ (v0.4 §1.4), the spread, and the phase coupling (both through c⁺ = (k tanh S)⁺). All of them now reach as far as the motion does. At d\* the coupling between partners rises from k = 0.67 to 0.90. I do not predict these side effects separately; T2 and G4 will show them.

**Alternatives considered, and not taken:**
- **a new concept born near what is active.** It would place each concept wherever the previous scene left the field, which is luck again, and it would change the fovea's gain, since the focus decides g;
- **a separate long-range term.** A second mechanism and a new constant, where changing one existing constant does the same job.

**The isolated ring (T7), computed in advance.** For a square with neighbours at t = 0.94 and opposites at t = −0.46, the force balance f_n(a) + f_o(a√2) = 0 gives neighbours **0.637** and opposites **0.900** under σ = 1, against 0.578 and 0.818 under σ = 0.5 (which T7 reproduced in v0.6 as 0.58 and 0.82). Domain C's regular tetrahedron keeps its side d\*(0.80) = 0.51.

---

## 2. Families follow association (replaces v0.3 §4's candidate families, for the v0.4 laws)

**What was wrong** (the G2 diagnosis and its node trees). A family is a connected component of sibling pairs with a phase lock L ≥ 50. S is never consulted. So:
- **nodes tie concepts that avoid each other:** N38{o4, o3} (seed 4) ties two objects with S < 0; N41{A3, B1} (seed 4) ties the two rings, which never share a scene;
- **nodes take part of a whole:** a family is whatever has locked by the time families are computed. Domain C ended as one family of its own four in 1 seed of 10 (seed 1). In the others it was split, as N36{C3, C2} and N38{C1, C0} in seed 0, or mixed with other concepts. Since v0.3 §4 has no regrouping, a split is permanent, and concepts in different nodes never feel each other again.

Both kinds split partner pairs in v0.6 (34 of 80 at some point in the run).

**The new rule.** At every family computation (every 500 steps, as before):
1. **The edges.** A sibling pair (i, j) is an edge only if L_ij ≥ 50 **and S_ij > 0**, with S as frozen at the last real step.
2. **The candidates.** The candidate families are the connected components of size 2 or more, as before.
3. **Closure.** A candidate is tested only if **no live sibling outside it has S > 0 with any of its members.** Otherwise it waits: it may be tested at a later computation, once its associates have joined it.

The continuation test, its threshold δ_c = 0.05, and v0.6's skip rule (a family that is exactly its parent's full member set is that node already) are unchanged.

**What this means.**
- **The edge rule** says a phase lock alone cannot tie two concepts that avoid each other.
- **Closure** says a family is the whole of a group of associates, never a part of one.
- **Why components, not cliques.** A ring's opposites have S < 0, so a rule requiring S > 0 between every pair would cut every ring into pairs. Under components, a ring can be one family, joined through its neighbours. Under closure, it must be all four.

**What it expects of S's signs.** In every v0.6 SUM-FB+ seed, S was positive for all 8 partner pairs and negative for all 28 object pairs (mean −2.3 to −2.6). Ring neighbours and domain C are expected to be positive from their co-arrivals (v0.6 §1's table); `runs.txt` does not record them. A chance positive S between a partner and anything else would hold that pair's family back for as long as it lasts. That is the rule working as written, and a risk for G2, stated in §7.

**CTRL keeps v0.3's rule,** as in v0.6, so that T1a remains a regression check. It is the same code with the same streams, so **CTRL's arms will repeat v0.6's exactly.**

---

## 3. The metaphor read-out: unchanged, and a hypothesis withdrawn

**My 19:16 UTC reading** of v0.6's failed control was that the read-out is faint: W = softmax(4⟨x, x⟩) turns spacings of about 0.6 against 0.85 into small weight differences, so noise decides the order of d(A → B) and d(A → C).

**Why that cannot be the cause.** d is the mean of a positive part, (W_A − gW_B)⁺, and the positive part scales with its argument. Near uniform weights, a different temperature rescales d(A → B) and d(A → C) by the same factor, to first order. So it cannot reorder them. A faint read-out makes both numbers small, but not their order noisy.

**What the trees suggest instead.** The control compares a ring with domain C, which should end as a regular tetrahedron (every pair t ≈ 0.8) whose W is uniform. In v0.6, C was one family of its own in only 1 seed of 10, so its geometry was whatever its fragments made it. The rings were also mixed into other nodes in several seeds. If §2 keeps C whole and §1 keeps the rings clean:
- **d(A → C)** is about the ring's own deviation from uniform, which is 0.038 for the ideal square under σ = 1 (`design-calcs.txt`);
- **d(A → B)** is the mismatch between two noisy squares.

So the read-out is kept exactly as registered in v0.3 §6 and scored as before. That way, a change in the control can only come from §1 and §2.

**One blind spot, reported, not scored.** ⟨xᵢ, xⱼ⟩ depends on the norms as well as the distances, so a ring concept with a larger norm draws more weight in every row. For equal norms, softmax(4⟨x, x⟩) is exactly softmax(−2d²). So Q10 is also reported under softmax(−2d²), the same read-out with the norms removed.

---

## 4. Checks (all must pass before any scored run)

| Check | What it tests | Passes if |
|---|---|---|
| **T1a, regression** | CTRL with v0.3's streams on seeds 100–109 | the v0.3 cluster counts, seed by seed, at linkage 0.3 |
| **T1b, no collapse** | SUM-FB+ on seeds 100–109 | at least 4 clusters at linkage 0.6, with 20 or more of the 28 pattern concepts alive, in at least 9/10 |
| **T2, the retina** | SUM-FB+, as in v0.5 | below 10 % |
| **T3, determinism** | SUM-FB+ | identical fingerprints |
| **T4a–d** | the metaphor measure and the tie rule on known answers | as in v0.6 |
| **T5, the sign** | as in v0.4 | unchanged |
| **T6, the two-body equilibrium** (known mathematics) | two isolated concepts with fixed t, moved by the law with σ = 1 and r₀ = 0.351 for 20 000 steps | for t ∈ {0.98, 0.94, 0.80, 0.50}, the distance ends within 1 % of d\*(t) from either side; for t = −0.5, it only grows. **New:** started 1.8 apart with t = 0.98, it ends within 1 % of d\* (computed: 52 steps) |
| **T7, a ring holds its shape** | as in v0.6, with the new σ and r₀ | the alignment succeeds under the tie rule in at least 9/10 pairs of starts. Expected spacing: neighbours about 0.64, opposites about 0.90 (§1) |
| **T8, no re-nesting** | on the T1b runs | no node has a single member that is itself a node, in 10/10 |
| **T9, the family rule** (new) | (a) known answers on a hand-built sibling set with L and S given; (b) every node made in the T1b runs | (a) two concepts with L ≥ 50 and S < 0 give no candidate; a locked positive pair with an unlocked third sibling that has S > 0 to one member is not tested; the same pair with that third sibling at S ≤ 0 is tested. (b) at its making, every node's members are connected by edges with L ≥ 50 and S > 0, and no sibling outside has S > 0 with a member, in 10/10 |

**T2−** (the retina test without feedback from above) is reported, not gating, as in v0.6.

---

## 5. Arms and measures

**Arms:** as in v0.6. CTRL-FB+, SUM-FB+, SUM-FB− and MAX-FB+; 10 seeds each (0–9); 50 000 steps. Outputs go to `results\stage2a-v07\`.

**The measures** are v0.6's, unchanged, including the read-out and the linkage.

**New descriptive measures:**
- **per partner pair:** its distance when both concepts first exist, and at the end (as in the G2 diagnosis);
- **families:** components found, blocked by closure, tested, refused by the continuation test, made into nodes. The same counts for components that are exactly one partner pair;
- **the open question of v0.6's 8 unbound pairs:** for each partner pair, the fraction of family computations from step 5 000 on at which it is an edge (L ≥ 50 and S > 0);
- **domain C:** the mean, smallest and largest distance among its four concepts;
- **the rings:** the norms of their concepts, and d(A → uniform) = mean (W_A − U)⁺;
- **Q10 under softmax(−2d²)** (§3);
- T2− on each arm's seed 0.

---

## 6. Predictions by Milo's Claude (recorded 2026-11-27, 00:07 UTC, before any v0.7 code)

These are mine (Claude's). The thresholds carried over from v0.6 are unchanged.

- **G1, no collapse.** SUM-FB+ and MAX-FB+ each end with at least 4 clusters at linkage 0.6, in at least 8/10 seeds. CTRL-FB+ ends with at most 2, in at least 8/10. *High* for SUM and MAX: only partners, ring neighbours and C attract, and concepts that avoid each other now repel at long range whenever they are active together. **CTRL's half is not a prediction:** CTRL repeats v0.6 exactly (§2), where it passed 8/10.
- **G2, pairs bind.** In SUM-FB+, at least 6 of the 8 pairs are bound, in at least 7/10 seeds. *Medium.*
  - **For:** capture should be fast (§1). §2 removes the mixed nodes that split partners. Partner nodes did pass the continuation test in v0.6 (N42{o1, s1}, N29{o5, s5} and others).
  - **Against:** v0.6's 8 pairs that sat at d\* with L of only 5–23 are unexplained. Closure can hold a family back. Pushes are as strong as the pull at equal distances.
- **G3, max beats sum.** MAX-FB+ ends with more clusters than SUM-FB+, in at least 6/10 paired seeds. *Low.* v0.6 gave 4/10, and nothing here aims at it.
- **G4, feedback from above.** The mean E_t is lower in SUM-FB+ than in SUM-FB−, in at least 8/10 paired seeds. *Low.* v0.6 gave 6/10, and nothing here aims at it.
- **G5, the rings keep their shape.** In SUM-FB+, for both rings, the mean distance between neighbours is less than between opposites, in at least 7/10 seeds. A seed missing a ring concept counts as a failure. *Medium-high.* v0.6 gave 10/10, and the opposites now repel at longer range.
- **G6, new: pairs are captured.** In SUM-FB+, at least 7 of the 8 partner pairs end closer than 0.6, in at least 8/10 seeds. *Medium-high.* This is the direct test of §1. v0.6 managed it in 1/10 (seed 6; the counts were 5, 4, 5, 5, 4, 6, 7, 5, 6, 5).
- **G7, new: families are of associates.** In SUM-FB+, no node mixes groups, in at least 9/10 seeds. The groups are the 8 partner pairs, ring A, ring B and domain C, and each elementary concept belongs to the group of the source it most often recognizes. A node mixes groups if its elementary descendants, at any depth, belong to two or more. *Medium-high.* This is the direct test of §2. In v0.6 such nodes were common (§2).
- **Q10, alignment, by the tie rule:** the alignment succeeds in at least 6/10 SUM-FB+ seeds. *Medium-high.* v0.6 gave 10/10. Cleaner squares bring the 8 dihedral maps closer to a tie among themselves, and the rule allows that.
- **Q10, control:** min d(A → B) < min d(A → C), in at least 7/10 SUM-FB+ seeds. *Medium-low.* It needs C whole and both rings clean, and two noisy squares to match better than a square matches uniform weights (about 0.038).
- **F4** is reported descriptively.

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

---

## 7. What is built in, and the holes

- **Built in:**
  - σ = 1, chosen from the birth distance of unit vectors (§1);
  - r₀ = 0.351, derived from σ and v0.6's d\*;
  - the edge rule and closure, both using only the sign of S, which is history.
- **The holes:**
  - **Closure rests on S's signs.** A chance positive S would hold a family back for as long as it lasts, and a group whose associates never all lock together never becomes a node.
  - **Still no regrouping.** A node made early cannot be corrected later, even when it is right but incomplete. Closure makes early nodes less likely, not impossible.
  - **The wider kernel widens attention, spread and phase coupling too** (§1). Their effects are not predicted separately.
  - **What pushed v0.6's far pairs apart** is still not measured. §1 shows only that the push and the pull are equal at equal distances.
  - **The read-out's norm sensitivity** stays in the scored measure, and is reported beside it (§3).
  - **CTRL is v0.3's code,** so it keeps both the nesting bug and the old family rule.
  - There are 10 seeds per arm.

---

## 8. Records and order of work

1. **Code:** `src\WorldOS2a7.cs`, a copy of `WorldOS2a6.cs` with §1, §2 and §5. `WorldOS2a6.cs` stays unchanged.
2. **Scripts:**
   - `run\run-2a-v07-checks.ps1`, with `-Smoke` repeating the CTRL fingerprint regression against v0.3 and v0.6;
   - `run\run-2a-v07.ps1`.
3. **Long runs** are started as detached processes.
4. **Order:** the checks first, and if any fails, report it and run no arm. Then the arms, their scoring and the run log below. Nothing above the run log is changed after any v0.7 run.

## Run log (appended; nothing above it changed)

**2026-11-27, 00:51 UTC: code written, as in §8.** `src\WorldOS2a7.cs` is a copy of `WorldOS2a6.cs` with §1, §2 and §5. The scripts are `run\run-2a-v07-checks.ps1` and `run\run-2a-v07.ps1`. Two additions, declared:
- **observer-only counters** for §5's family counts, pair edges and starting distances;
- **a test hook** that lets the family rule read S from a hand-made table. Only T9a uses it; it is empty in every run.

**00:54 UTC: smoke test** (`results\stage2a-v07\smoke.txt`). A code test only. Fingerprints over 3 000 steps at seed 3:

| Comparison | Result |
|---|---|
| CTRL on v0.3's streams against v0.3 | identical (A272D08720648BF1) |
| CTRL-FB+ against v0.6 | identical (1A8D8CA8C1ADA94E): CTRL is unchanged |
| SUM-FB+ and SUM-FB− against v0.6 | both different, as they must be, since the law changed |

The constants come out as σ = 1, r₀ = 0.3511 and d\*(0.98) = 0.4479.

**00:54 UTC: checks started** as a detached process.

**2026-11-27, 01:20 UTC: checks** (`results\stage2a-v07\checks.txt`; 1 568 s). **13 pass, 1 fail. T5 fails, 8/10 against the 9 it needs.** So, as §8 orders, no arm is run.

| Check | Result |
|---|---|
| **T6** | every two-body distance ends at d\*(t) to 4 decimals, from both sides. From 1.8 apart, the pair is within 1 % at step 52, as computed in §1 |
| **T7** | 10/10, with neighbours at 0.64 and opposites at 0.90, as computed in §1 |
| **T9a** | all five known answers come out right |
| **T9b** | no node broke §2 at its making, in 10/10 |
| **T2** | 0.65 % |
| **T1a** | CTRL reproduces v0.3, seed by seed |
| **T1b** | 12–17 clusters at 0.6, with 24–28 of the 28 pattern concepts alive (v0.6: all 28 in every seed) |
| **T3, T4a–d, T8** | pass |
| **T5** | **fail, 8/10.** Seed 104 has 6 of 8 pairs positive. Seed 106 has all 21 of its object pairs negative, but T5 needs 26 of 28, so a missing object concept fails it |

**Descriptive** (not gating):
- **T2−:** 0.00 % for SUM-FB− and 0.33 % for MAX; CTRL 53.5 %, of a tiny error.
- **Very few nodes:** 0–4 per run, against 10–17 in v0.6's T1b. Per run, 459–919 components were found; closure held back 306–616 of them, 111–257 were tested, and 0–4 became nodes.
- **Mixed nodes:** one each in 4 of the 10 runs, even under §2.

**2026-11-27, 01:22–01:30 UTC: diagnosis of T5, not scoring** (`run\run-2a-v07-diagnose-T5.ps1` with `run\T5Diag.cs`; `results\stage2a-v07\diagnose-T5.txt`, 479 s). It reruns T1b's 10 SUM-FB+ worlds. T5's counts come out identical to `checks.txt` in 10 of 10. `diagnose-T5-smoke.txt` (3 000 steps) is a code test only.
- **The sign is right wherever both concepts exist.** No object pair has S ≥ 0 in any seed. Every existing partner pair has S > 0 but one: seed 102's pair 6 (S = −1.00), whose two concepts had just been re-created as candidates.
- **T5 fails because pattern concepts are missing at the end.** Seed 104 has no concept for s0, s3, C1 or C2, so 2 of its pairs are absent. Seed 106 has none for o7, so it has only 21 object pairs.
- **Why they are missing: the same concepts are deleted again and again.**
  - **How often.** In every seed, some pattern concepts are deleted 15–20 times, about once every 2 500 steps, to the end of the run. In seed 104, for example: s0 ×19, s3 ×17, s4 ×17, o4 ×16, C1 ×18 and C2 ×17.
  - **The cycle.** Each time, the concept is re-created at its next observation as a new candidate with no history. It is not consolidated within 2 000 steps, and is deleted again.
  - **Partners often cycle together:** o6 and s6 in seeds 102 and 105, o0 and s0 in 107, o5 and s5 in 108, o4 and s4 in 104.
- **A likely link, not measured.** A concept that joins a node is consolidated with it (v0.3, Amendment 1). v0.6 made 10–17 nodes per T1b run, where all 28 pattern concepts were alive at the end in every seed. v0.7 made 0–4. So far fewer concepts are kept by joining a node, and one that the elementary continuation test finds redundant keeps cycling.
- **What it would mean for the arms.** The same cycling would hit G2 and G6, because a re-created pair starts again with no S and no L.

**Waiting on Milo:** run the arms with T5's failure logged as a departure, or hold them for a v0.8.

**2026-11-27, 01:42 UTC: Milo's decision, "Run them, log it".** The 40 scored arms are run although T5 failed. **This is a departure from §8,** which says no arm is run when a check fails. T5's failure is recorded above, with its diagnosis: the signs are right, but pattern concepts are missing at the end. The arms are scored exactly as §6 registered them, with nothing changed.

**2026-11-27, 01:42–02:20 UTC: the 40 scored arms, and their scoring** (`results\stage2a-v07\runs.txt`, `verdicts.txt`; per run also `arm<NAME>_seed<k>_pairs.csv`, with the node tree). Run on Milo's decision despite T5, the departure logged above. **5 pass, 4 fail.**

| Prediction | Result | Detail |
|---|---|---|
| **G1, no collapse** | **pass** | SUM ≥ 4 clusters in 10/10 (11–21) and MAX in 10/10; CTRL ≤ 2 in 8/10. CTRL's rows are identical to v0.6's, column for column, as §2 said they would be |
| **G6, pairs are captured** | **pass, 8/10** | pairs ending closer than 0.6, per seed: 5, 6, 8, 7, 7, 7, 7, 7, 8, 7 (v0.6: 1/10). The mean pair distance is 0.45–0.81, against 0.66–1.23 in v0.6 |
| **G5, the rings keep their shape** | **pass, 9/10** | seed 8 has no ring B concept for one source at the end, so it counts as a failure |
| **Q10, alignment** | **pass, 9/10** | seed 8 again |
| **G3, max beats sum** | **pass, 6/10** | |
| **G2, pairs bind** | **fail, 0/10** | pairs bound: 1, 0, 0, 0, 0, 0, 2, 0, 0, 0. Only 0–3 nodes per run |
| **G7, families are of associates** | **fail, 8/10** | one mixed node each in two seeds. Seed 6: N63{N67{o0, s0}, N68{s3, o3}}, two partner nodes tied together. Seed 7: N31{A0–A3, B0–B3}, the two rings in one node. Both obeyed §2 (no rule violation in any run) |
| **Q10, control** | **fail, 5/10** | in 4 seeds a C or B concept is missing at the end, so d(A → C) or d(A → B) cannot be computed, and the seed fails. Of the 6 seeds where both exist, 5 pass |
| **G4, feedback from above** | **fail, 7/10** | |

**Descriptive** (§5):
- **Captured, but not tied.** Per SUM-FB+ run:
  - **families that are exactly one partner pair:** 227–421 found; 137–298 held back by closure; 49–119 tested; **0–2 made into nodes.** So the continuation test refused nearly every partner family it saw;
  - **many captured pairs barely lock phase.** In seed 6, for example, pairs 1, 4, 5 and 6 sit at d\* with S between 2.0 and 2.9, but their L at the end is 0–3, and they were edges at only 0–10 % of family computations. Pairs 0, 2 and 3 were edges at every one;
  - **the nodes that did form:** whole C (seeds 3, 4); one partner pair (seed 0) or two (seed 6); ring A without A2, which was deleted at the time (seed 9); the two rings together (seed 7).
- **Deletion cycling,** as in T5's diagnosis: 43–81 % of candidates were deleted unconsolidated (F4; v0.6: 7–26 %), with 26–28 of the 28 pattern concepts alive at the end.
- **The read-out's blind spot had no effect:** every ring concept ends at the norm cap, ‖x‖ = 2, in every seed where it exists. So softmax(−2d²) gives the same control score, 5/10. SUM-FB− scores 7/10 and MAX 7/10 under it, not scored.
- **C's geometry,** where C is whole: mean side 0.47–0.75 (d\*(0.80) = 0.51).
- **MAX's rings** are pushed far apart, with neighbours 1.5–2.1 apart and opposites 2.4–3.8.

**What I read in this, for the record.** These are hypotheses, not findings.
1. **§1 works.** Capture went from 1/10 to 8/10 seeds, with d\* unchanged.
2. **Binding now stops at the continuation test.**
   - **What the test asks.** It makes a node only if tying the members' activations *changes* the imagined continuation by more than 0.05.
   - **Why partners now fail it.** A captured partner pair is co-active, and under σ = 1 its coupling at d\* is stronger (k = 0.90 against 0.67). So tying the two changes little.
   - **Why it passed in v0.6.** Most of v0.6's nodes tied concepts that are *not* co-active, which tying changes a great deal. §2 has now removed those.
   - **So the test as written favours exactly the families that should not be families.**
   - **Disclosed:** I weighed this risk while designing v0.7, and set it aside because partner nodes had formed in v0.6. It is not in §7.
3. **The deletion cycling follows from 2.** A concept is kept for good when it joins a node, so with almost no nodes, concepts that the elementary test finds redundant are deleted again and again. That costs the measures concepts at the end: T5, G5 in seed 8, and the Q10 control in 4 seeds.
4. **Phase locking is a second, separate gap.** Several pairs at d\* with strong S never lock. This is the same thing as v0.6's 8 unexplained pairs, now seen more often. Its cause is not measured.

**Options for a v0.8,** not decided:
- **a family test that refuses only loss:** make a node when tying the members loses nothing, in every context. That is stage 1's gate, and v0.3 §1's first lesson;
- **a diagnosis of the phase locks** of captured pairs.

**2026-11-27, 02:56–03:04 UTC: diagnosis of binding, not scoring** (`run\run-2a-v07-diagnose-binding.ps1` with `run\BindDiag.cs`; `results\stage2a-v07\diagnose-binding.txt`, 486 s). `diagnose-binding-smoke.txt` (6 000 steps) is a code test only.
- **What it needed.** Two observer-only hooks were added to `src\WorldOS2a7.cs` after the scored runs: one at the continuation test, one at closure. Both are empty in every run, and they only read. The file as it ran is kept as `results\stage2a-v07\WorldOS2a7_as-run.cs.txt` (SHA-256 ec12aaef…ad92e).
- **Same worlds.** It reruns the 10 SUM-FB+ arms. They are the same worlds as the scored runs on 11 columns in 10 of 10, including every family count.

**What it found.** Three separate barriers, each enough to stop binding by itself.

1. **The continuation test passes nothing.**
   - **Partner-pair families:** 797 reached the test. For 794 of them, d ≤ 0.05; the median is 0.0000, and almost no context showed any difference at all.
   - **Other families:** 672 reached it, with a median d of 0.0035; 667 had d ≤ 0.05.
   - **So tying associates changes nothing in imagination.** The test makes a node only when tying *changes* the continuation. Under §2 every family that reaches it is a group of associates, so it refuses almost all of them. This confirms my reading of 02:20 UTC. That v0.6's nodes passed because they tied non-associates is still inferred, not measured.
2. **Closure is held back by passing associations.**
   - **The count:** 1 881 partner-pair components were held back.
   - **The blockers:** another sound (1 464 times), another object (1 394), domain C (155), the rings (189) and nodes (24). Only 236 of the 3 226 blockers were candidates; the rest were consolidated concepts.
   - **A likely cause, not measured.** 20 % of regular scenes pair an object with a random sound, and S's running averages forget over about 1 000 steps (α = 0.001). So one such scene can give the object and that sound a positive S for a while. Those are exactly the two biggest blocker types. The S values at blocking were not recorded.
3. **Phase locking is partial, and the lock count leaks.**
   - **Most captured pairs do lock:** 68 of the 69 lock in at least half of their co-active steps from step 5 000 on.
   - **How the share falls with mismatch:** by |Δω|/K (frequency mismatch over the coupling the pair gets), the mean locked share is 0.84 for pairs below 0.25, and 0.58 for pairs at 0.25–0.5.
   - **Why the count stays low.** L gains 1 per locked step and loses 10 % per unlocked one, so it settles near (1 − p)/(0.1 p) for a share p of unlocked steps. Reaching 50 needs more than about 83 % of steps locked.
   - **In practice,** pairs above about |Δω|/K ≈ 0.1 end with L of 0–40, and below 50 at most family computations. A frequency mismatch leaves a steady phase offset, ψ = arcsin(|Δω|/K), and the threshold cos(Δθ) > 0.9 counts a steady offset of about 20° or more as unlocked.
   - **v0.6's 8 unexplained pairs** were very likely this.

**What it means for v0.8.** These are options, not decisions.
- **The family test:** make a node when tying the members loses nothing in any context, rather than when it changes something. On this data such a test would accept nearly every family that reaches it, so §2 would do all the selecting.
- **Closure:** a blocking association that is not just a passing coincidence, for example a longer memory for S or a threshold above zero. Or drop closure and keep the edge rule.
- **The lock:** count a pair as locked when its phase difference is steady, the usual definition of phase locking, rather than when it is near zero. Or narrow the spread of natural frequencies.
