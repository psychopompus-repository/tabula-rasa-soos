# World OS, stage 2a, design v0.6: concepts that keep their distance

**Recorded 2026-11-26, 18:05 UTC, before any v0.6 code.**

**What this version is.** It changes three things in stage 2a:
1. **the field law,** which gets a preferred distance;
2. **a code bug in families,** found after v0.5's arms;
3. **the metaphor measure's tie rule.**

It then re-registers the checks and the predictions. Everything else in v0.5 stays in force:
- the absolute kernel;
- the sign set by history;
- the feedback from above that predicts change;
- the streams;
- the arms.

v0.5 and its run log are kept unchanged.

**What it was designed after, disclosed.** It comes after v0.5's 40 scored arms (17:43 UTC), the Q10 tie diagnosis (17:51 UTC), and a reading of the node counts in `results\stage2a-v05\runs.txt` (18:00 UTC). So all three changes answer results already seen, and this says so. Thresholds that carry over are kept as they were.

---

## 1. The preferred distance (replaces v0.4 §1.3's motion)

**What was wrong.** In v0.4 and v0.5 a pair of concepts had one signed term, k·tanh(S).
- **Concepts that attract** pull harder the closer they get, and nothing stops them at a spacing. So associated concepts merge into a point, and a chain of neighbours merges a whole ring (v0.5 run log, 17:51 UTC).
- **Milo's pareidolia article** (2026-09-27) was a *balance*: an attraction threshold k_a against a repulsion R, with net behaviour set by which is larger. v0.4 kept the article's kernel, but not its balance.

**The new motion.** For each active concept i and each active sibling j:

  Δxᵢ = η Σⱼ [ kᵢⱼ tanh(Sᵢⱼ) − β e^(−dᵢⱼ² / (2 r₀²)) ] (xⱼ − xᵢ),

with η = 0.05, kᵢⱼ = e^(−dᵢⱼ²/(2σ²)), σ = 0.5 (as in v0.4), **β = 2** and **r₀ = 0.3**.

- **The first term** is the resemblance term of v0.4: it attracts concepts that have arrived together, and repels those that avoid each other.
- **The second term is exclusion:** every concept takes up room. It acts between every pair of active siblings, whatever their history. It is short-ranged: e^(−d²/0.18) is 0.04 at d = 0.75, and 10⁻⁵ at the typical distance √2. So it does not touch strangers far apart.
- **Why this has an equilibrium.** Because r₀ < σ, the exclusion falls off faster than the attraction. For t = tanh S > 0, the net force on a pair is zero at

  d\*(t) = √( 2 ln(β/t) / (1/r₀² − 1/σ²) ), where 1/r₀² − 1/σ² = 7.11.

  It is stable: closer than d\*, the pair is pushed apart; farther, it is pulled together. For t ≤ 0 there is no equilibrium, and the pair is pushed apart.

  | Association | S | t | d\* |
  |---|---|---|---|
  | a partner pair | ≈ 2.4 | 0.98 | **0.45** |
  | ring neighbours | ≈ 1.75 | 0.94 | **0.46** |
  | domain C, every pair | ≈ 1.1 | 0.80 | **0.51** |
  | a weak association | — | 0.1 | 0.92 |

  So strongly associated concepts sit about 0.45 apart, not at 0. A ring can then hold its shape: neighbours at about 0.46, and opposites pushed out further by their negative S.
- **β and r₀ are my choices,** made so that d\* ≈ 0.45–0.5 leaves the metaphor read-out room to see a shape. β = 2 is needed: with β ≤ 1, a pair with t → 1 would still merge (d\* → 0).
- **In the MAX arm,** only the resemblance term is reduced to its strongest positive and most negative contributions (as in v0.4). **The exclusion is summed over all active siblings in both arms.** It is a different mechanism (room, not resemblance), so the sum-against-max question does not apply to it.
- **Unchanged:**
  - the spread and the phase coupling use only the positive resemblance contributions c⁺ = (k tanh S)⁺, never the exclusion;
  - the update is synchronous;
  - ‖x‖ ≤ 2 is kept.
- **Two concepts at exactly the same x** feel no exclusion, since xⱼ − xᵢ = 0. This cannot arise from distinct observations, and it is declared, not handled.

---

## 2. The family bug (a fix to the code of v0.3–v0.5)

**What was found** (18:00 UTC, from v0.5's `runs.txt`): SUM-FB+ made 15–78 nodes per run, but only 1–6 were at the top level. The cause is in the code of §4 of v0.3:
1. When a family becomes a node, its members' pair locks L are kept.
2. The members are now siblings *inside* the node.
3. So 500 steps later the same members form a candidate family again, pass the same test, and a new node is made inside the old one.
4. This repeats, nesting one chain of single-member nodes after another.

v0.3 §4 says "no regrouping", so this was never intended.

**The fix.** A candidate family is skipped if it is exactly the full member set of its common parent node, because it is already that node.

**CTRL keeps the bug.** CTRL stays the v0.3 code as it ran, so that T1a remains a regression check on v0.3. The fix applies to the v0.4 law and later (SUM and MAX). This is declared, and it means CTRL's node counts are not comparable.

---

## 3. The metaphor measure's tie rule (replaces Amendment 1's tie rule for scoring)

**What was wrong.** Ties went to the first map in lexicographic order, which is 0123, the identity, and that is dihedral. In v0.5 every "pass" of Q10's alignment was such a tie (the run log, 17:51 UTC).

**The new rule.** The alignment succeeds for a seed only if **every** map attaining the minimum of d(A → B), within 10⁻⁹, is dihedral.
- **A symmetric ring against a ring** is ties among the 8 dihedral maps only, so it **succeeds**.
- **All 24 maps tied** means no alignment, so it **fails**.

Under this rule, v0.5's alignment would have scored **0/10**. Its verdict stays as scored. This is stated so that the two are compared fairly.

**The control,** d(A → B) < d(A → C), is unaffected, because it compares minima, not maps.

---

## 4. Checks (all must pass before any scored run)

| Check | What it tests | Passes if |
|---|---|---|
| **T1a, regression** | CTRL with v0.3's streams on seeds 100–109 | the v0.3 cluster counts, seed by seed, at linkage 0.3 |
| **T1b, no collapse** | SUM-FB+ on seeds 100–109 | at least 4 clusters, with 20 or more of the 28 pattern concepts alive, in at least 9/10. **The linkage is now 0.6** (see below) |
| **T2, the retina** | SUM-FB+, as in v0.5 | below 10 % |
| **T3, determinism** | SUM-FB+ | identical fingerprints |
| **T4a–c** | the metaphor measure | as before |
| **T4d, the new tie rule, on known answers** | a symmetric ring against itself, and uniform W against uniform W | the ring succeeds, with 8 minimizers, all dihedral; the uniform pair fails, with 24 minimizers |
| **T5, the sign** | as in v0.4 | unchanged |
| **T6, the two-body equilibrium** (known mathematics) | two isolated concepts with fixed t, moved by the §1 law for 20 000 steps | for t ∈ {0.98, 0.94, 0.80, 0.50}, the distance ends within 1 % of d\*(t) from either side; for t = −0.5, the distance only grows |
| **T7, a ring holds its shape** (end to end, no world) | four isolated concepts with a fixed ring S (neighbours t = 0.94, opposites t = −0.46), random starts within 0.3 of a common point, run for 20 000 steps, W read out as in v0.3 §6. Two independent starts are compared, one relabelled by a random dihedral map | the alignment succeeds under the new tie rule in at least 9/10 pairs of starts |
| **T8, no re-nesting** | on the T1b runs | no node has a single member that is itself a node, in 10/10 |

**Why the linkage changes to 0.6.** Associated concepts now sit at about 0.45–0.5, so a linkage of 0.3 would split every family into separate points, and "no collapse" would be true by construction. 0.6 is about 1.3·d\*: it joins concepts at their equilibrium spacing, and keeps strangers (typically √2 apart) separate. It was chosen from d\* before any v0.6 run. T1a keeps 0.3, because it reproduces v0.3.

**T2−** (the retina test without feedback from above) is kept, but **reported, not gating.** In v0.5 it failed only because FB−'s error was already lower before freezing; both arms reached the same floor. A gating check should test this version's law, and T2− is about the comparison G4 tests. So it moves to the descriptive measures. This is a change to a check, made after seeing it fail, and it is declared as such.

---

## 5. Arms and measures

**Arms:** as in v0.5. CTRL-FB+, SUM-FB+, SUM-FB− and MAX-FB+; 10 seeds each (0–9); 50 000 steps. Outputs go to `results\stage2a-v06\`.

**The measures** are v0.5's, with:
- **clusters at linkage 0.6;**
- **Q10's alignment by the new tie rule,** with the number of minimizers and how many are dihedral.

**New descriptive measures:**
- nodes made, and the maximum nesting depth;
- for each partner pair: the final distance in x, and the final lock value L;
- for rings A and B: the mean distance between neighbours and between opposites;
- T2− on each arm's seed 0.

---

## 6. Predictions by Milo's Claude (recorded 2026-11-26, 18:05 UTC, before any v0.6 code)

These are mine (Claude's). The thresholds carried over from v0.5 are unchanged.

- **G1, no collapse.**
  - SUM-FB+ and MAX-FB+ each end with at least 4 clusters at linkage 0.6, in at least 8/10 seeds;
  - CTRL-FB+ ends with at most 2, in at least 8/10.

  *Medium-high.* This is partly seen already: v0.5's CTRL collapsed, and v0.5's SUM had 15–23 clusters at 0.3. The new law and the new linkage are unseen.
- **G2, pairs bind.** In SUM-FB+, at least 6 of the 8 pairs are bound, in at least 7/10 seeds. *Low-medium.* v0.5 managed only 3/10, and I have not diagnosed why. The nesting fix does not obviously change it, so the new pair measures in §5 are there to show where binding stops.
- **G3, the pile-up.** MAX-FB+ ends with more clusters than SUM-FB+, in at least 6/10 paired seeds. *Low.* v0.5 gave 2/10.
- **G4, feedback from above.** The mean E_t is lower in SUM-FB+ than in SUM-FB−, in at least 8/10 paired seeds. *Low-medium.* v0.5 gave 7/10.
- **G5, new: the rings keep their shape.** In SUM-FB+, for both ring A and ring B, the mean distance between neighbours is less than the mean distance between opposites, in at least 7/10 seeds. A seed missing a ring concept counts as a failure. *Medium.* This is the direct test of §1.
- **Q10, alignment, by the new rule:** the alignment succeeds in at least 6/10 SUM-FB+ seeds. *Low-medium.* It needs both rings to hold *and* the noise of the world not to break the symmetry into a non-dihedral best map.
- **Q10, control:** min d(A → B) < min d(A → C), in at least 7/10 SUM-FB+ seeds. *Low-medium.* C should end as a clique, with W_C near uniform, so a ring A finds a shortfall against it.
- **F4** is reported descriptively.

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

---

## 7. What is built in, and the holes

- **Built in:**
  - exclusion, with its β and r₀ (my choices, stated in §1);
  - the linkage of 0.6 (derived from d\*);
  - the tie rule.
- **The holes:**
  - **Only active concepts exclude each other.** Two concepts never active at the same time can sit on top of each other. That is fine for recognition, which uses keys, not x, but the read-outs see it.
  - **The equilibrium of a whole family is not the two-body d\*.** With several neighbours the spacing shifts, so d\* is a guide, not a prediction.
  - **The cause of weak binding (G2) is still unknown.** v0.6 measures where it stops, but does not claim to fix it.
  - **CTRL keeps the nesting bug,** declared in §2.
  - There are 10 seeds per arm.

---

## 8. Records and order of work

1. **Code:** `src\WorldOS2a6.cs`, a copy of `WorldOS2a5.cs` with §1–§5. `WorldOS2a5.cs` stays unchanged.
2. **Scripts:**
   - `run\run-2a-v06-checks.ps1`, with `-Smoke` repeating the CTRL fingerprint regression against v0.3;
   - `run\run-2a-v06.ps1`.
3. **Long runs** are started as detached processes.
4. **Order:** the checks first, and if any fails, report it and run no arm. Then the arms, their scoring and the run log below. Nothing above the run log is changed after any v0.6 run.

## Run log (appended; nothing above it changed)

**2026-11-26, 18:07 UTC: code written, as in §8.** `src\WorldOS2a6.cs`, with the scripts `run\run-2a-v06-checks.ps1` and `run\run-2a-v06.ps1`.

**18:09 UTC: smoke test** (`results\stage2a-v06\smoke.txt`). A code test only. Fingerprints over 3 000 steps at seed 3:

| Comparison | Result |
|---|---|
| CTRL on v0.3's streams against v0.3 | identical (A272D08720648BF1) |
| CTRL-FB+ against v0.5 | identical (1A8D8CA8C1ADA94E): CTRL is unchanged |
| SUM-FB+ and SUM-FB− against v0.5 | both different, as they must be, since the law changed |

**18:09 UTC: checks started** as a detached process.

**2026-11-26, 18:36 UTC: checks** (`results\stage2a-v06\checks.txt`; 1 571 s). **12 pass, 0 fail.**

| Check | Result |
|---|---|
| **T6** | every two-body distance ends at d\*(t) to 4 decimals, from both sides; t = −0.5 only grows |
| **T7** | an isolated ring holds its shape in 10/10, with neighbours at 0.58 and opposites at 0.82. Wider than the two-body d\* of 0.46, as §7 warned, but a ring. The alignment succeeds, with 1 or 2 minimizers, all dihedral |
| **T4d** | the tie rule works on its known answers |
| **T2** | 0.09 %, against 6.45 % in v0.5 |
| **T1a** | CTRL reproduces v0.3, seed by seed |
| **T1b** | 14–20 clusters at 0.6, with all 28 pattern concepts alive in every seed |
| **T5** | 10/10 |
| **T8** | no single-member chains, with 10–17 nodes per run |
| **T3, T4a–c** | pass |

**Descriptive** (not gating):
- **T2−:** 0.00 % for SUM-FB− and 0.09 % for MAX; CTRL 53.5 %, of a tiny error.
- **The nesting depth is still 3–7.** Nodes are joining other concepts and nodes to make larger families, rather than repeating themselves. The design allows this, and it is noted for reading G2.

**18:36 UTC: the scored arms started** as a detached process, as §8 orders.

**2026-11-26, 18:37–19:16 UTC: the 40 scored arms, and their scoring** (`results\stage2a-v06\runs.txt`, `verdicts.txt`). **3 pass, 4 fail.** This version ran with every check passed and no departure.

| Prediction | Result | Detail |
|---|---|---|
| **G1, no collapse** | **pass** | SUM ≥ 4 clusters in 10/10 (14–20) and MAX in 10/10; CTRL ≤ 2 in 8/10. CTRL had 1 cluster in every seed, but 2 seeds had fewer than 20 pattern concepts |
| **G5, the rings keep their shape** | **pass, 10/10** | in every SUM-FB+ seed, both rings have neighbours closer than opposites (A: 0.46–1.37 against 0.63–1.57) |
| **Q10, alignment, by the new rule** | **pass, 10/10** | **every seed has a unique minimizer, and it is dihedral.** Unlike v0.5, these are not ties. The metaphor by structure alone (A ↔ B) is found. For comparison, not scored: SUM-FB− 8/10, MAX 1/10 |
| **Q10, control** | **fail, 5/10** | d(A → C) is often as small as d(A → B) |
| **G2, pairs bind** | **fail, 2/10** | pairs bound: 6, 5, 2, 4, 7, 4, 4, 5, 4, 5 |
| **G3, max beats sum** | **fail, 4/10** | |
| **G4, feedback from above** | **fail, 6/10** | the mean E is about the same with and without it: 0.70–0.77 against 0.66–0.81 |

- **F4 (descriptive):** 7–26 % of candidates deleted.
- **Nodes:** 8–15 per run, nested 2–7 deep.

**What I read in this, for the record.** These are hypotheses, not findings.
1. **The control fails because the read-out is faint.** The rings hold, but W = softmax(4⟨x, x⟩) turns spacings of about 0.6 against 0.85 into small differences of weight. So d(A → B) and d(A → C) are both small (0.01–0.07), and noise decides their order. The read-out's temperature, 4, was fixed in v0.3 for positions that were meant to be farther apart.
2. **G2 fails because partner pairs end about 0.9 apart** (mean pair distance 0.66–1.23 in SUM-FB+), far from d\* ≈ 0.45, even though their S is strongly positive.
   - **The likeliest cause:** consolidation puts o_k and s_k into *different* nodes early. Concepts move only under their siblings, so once a pair is split it never feels its own attraction again.
   - **Not yet checked.** A diagnosis would check, for each unbound pair, whether its two concepts have different parents.
3. **MAX's rings (not scored)** have opposites much farther than neighbours, but its alignments tie with non-dihedral maps. Under max, each concept follows only its strongest neighbour, so a ring breaks into pairs.

**2026-11-26, 20:59–21:07 UTC: diagnosis of G2, not scoring** (`run\run-2a-v06-diagnose-G2.ps1` with `run\G2Diag.cs`; `results\stage2a-v06\diagnose-G2.txt`, `diagnose-G2-start.txt`). Nothing is scored or changed.
- **What it does.** It reruns the 10 SUM-FB+ arms one step at a time and follows each partner pair (o_k, s_k):
  - whether its two concepts are siblings;
  - when they were first split, and by which node;
  - their distance over time, against d\*(tanh S).
  
  Both reruns are the same worlds as the scored runs. pairs_bound, pair_dist, pair_L and meanS_pair are identical in 10 of 10 seeds.
- **How it ran:**
  - **20:59–21:02 UTC:** the first run (128 s).
  - **21:03 UTC:** I added the `-Start` mode, which records each pair's distance when both concepts first exist. Its first detached launch at 21:03 stopped at compilation, on a variable-name clash. I fixed that and relaunched at 21:05 (129 s).
  - The smoke files `diagnose-G2-smoke.txt` (5000 steps) and `diagnose-G2-start-smoke.txt` (2000 steps) are code tests only.

**What it found.** My hypothesis of 19:16 UTC (item 2 above) was **partly wrong.**

1. **The distance is decided at the start, by the kernel's reach, not by splitting.**
   - **Where pairs start.** A concept starts at its first observation, so a pair starts about √2 apart: 1.41 on average, ranging from 0.95 to 1.84. There the pull's kernel, k = e^(−2d²), is about 0.02.
   - **Which pairs come together:**

     | Starting distance | Pairs that reached d\* ≈ 0.45 |
     |---|---|
     | below 1.5 | **53 of 53** |
     | 1.5–1.6 | 8 of 11 |
     | 1.6 or more | **1 of 16** (k ≤ 0.006) |

   - **The 18 pairs never captured** were 1.6–2.0 apart by step 5000, while still siblings. They were then pushed out further, to 1.5–2.7 by the end. 7 of them were never split at all. What pushes them out is not measured.
   - **These 18 pairs make up about 90 % of the excess** of the mean pair distance over d\*. The other 62 pairs average 0.51.
2. **Splitting is real, but late, and it is not what keeps pairs apart.**
   - **When.** 34 of 80 pairs were split by a node at some point, but only 3 by step 5000. The median first split is at step 16500.
   - **What it does to near pairs.** They were split after they had reached d\*. Afterwards they drift from 0.45 to a mean of 0.60 (0.37–0.98).
   - **Which nodes split them.** Every split came from a node that put one partner with concepts it has no association with: {s1, s3}, {s4, o3}, {s4, o1}, {o4, o3}, {o1, s3}, {o1, s6}, {o2, A1}, and larger mixed nodes.
   - **An example.** N38{o4, o3} (seed 4) ties two objects whose S is negative. All 28 object pairs have S < 0 in every SUM-FB+ seed (`runs.txt`).
   - **Why this can happen.** The family rule tests the phase lock L ≥ 50 and the imagination test, never S. How concepts with no positive coupling come to lock phase is not measured.
3. **Why G2's count fails.** There are 34 unbound pairs at the end:
   - **16 were never captured** (7 still siblings at the top level, 9 split later);
   - **10 sit near d\*,** but were split by a node that holds one partner and not the other;
   - **8 sit at d\* as top-level siblings,** but were never tied into a node. Their L at the end is 5–23, below the family threshold of 50. Whether their L never reached 50 at a consolidation, or the imagination test refused them, is not measured.

**What this means for v0.7.** These are options, not decisions.
- **The reach of the pull.** σ = 0.5 was set for the spacing at d\*, but pairs start at about √2. The pull only reaches them by luck. Possible fixes:
  - a wider attraction kernel;
  - a different starting place for new concepts;
  - a separate long-range term.
- **The family rule.** It could require S > 0 among a family's members, so that a phase lock alone cannot tie concepts that avoid each other.
- **Q10's faint read-out** (item 1 above) is a separate question.
