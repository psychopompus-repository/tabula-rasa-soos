# World OS, stage 2a, design v0.8: families that compress, judged on what lasts

**Recorded 2026-11-27, 03:40 UTC, before any v0.8 code.**

**What this version is.** It changes three things in how families form, one for each barrier the binding diagnosis found:
1. **the direction of the family test** (§1);
2. **the association that edges and closure use** (§2);
3. **what counts as a phase lock** (§3).

The field law is v0.7's, unchanged: the reach (σ = 1, r₀ = 0.351), the exclusion, the sign set by history, the feedback from above that predicts change. So are the streams, the arms, the linkage of 0.6, the read-out, the tie rule, the elementary candidates' test and the deletion window. v0.7 and its run log are kept unchanged.

**What it was designed after, disclosed.**
- v0.7's checks (T5 failed), its 40 scored arms (run on Milo's decision, 02:20 UTC), and the T5 and binding diagnoses (01:30 and 03:04 UTC);
- two design calculations, both on the scene schedule alone, with no field and no world (`run\calc-2a-v08-design.ps1` → `results\stage2a-v08\design-calcs.txt`). The first version (03:36 UTC) covered only the regular scenes; it is superseded by the second (03:37 UTC), which covers the full schedule. Both are reported below.

No world has been run under v0.8. Thresholds that carry over are kept as they were.

---

## 1. The family test, turned the right way round (replaces v0.3 §4's test for families, for the v0.4 laws)

**What was wrong.** v0.3 §4 makes a node when tying the members' activations *changes* the imagined continuation by more than δ_c = 0.05 in some context. The binding diagnosis found that tying a group of associates changes nothing: 794 of 797 partner families, and 667 of 672 others, had d ≤ 0.05. So the test refused almost every family §2 of v0.7 let through, and v0.6's nodes passed only by tying concepts that are *not* associated.

**Why it was backwards.** The test comes from Milo's post of 2026-08-26, §7. There, consolidation is the search for a residue R that keeps the continuation, Cont_k(R) = Cont_k(M). If the equality holds, the reduction kept the structure; if it fails, the compression was too aggressive.
- **Deleting an elementary candidate** is a reduction. v0.3 keeps a candidate when deleting it changes the continuation, which agrees with §7.
- **Tying a family into one node** is also a reduction: one unit where there were several. By §7 it is allowed when it keeps the continuation. v0.3 allowed it only when it did not. So v0.3's family test inverted the criterion its own candidate test follows.

It is also stage 1's gate: a change is let through when it loses nothing, in any context lived through.

**The new test.** A candidate family becomes a node if, **in every one of the 10 contexts, tying its members changes the imagined continuation by at most δ_c = 0.05**: max over contexts of d ≤ δ_c. The distance d, its contexts, imagination and δ_c are unchanged.

**What to expect from it.** On v0.7's data it would accept nearly every family that reaches it, so §2 does almost all of the selecting. The test still refuses ties that lose something. Both of v0.7's mixed nodes, the two partner nodes tied together and the two rings tied together, were made *because* tying them changed the continuation by more than 0.05. Under §1 both would be refused.

**CTRL keeps v0.3's test,** as before.

---

## 2. Families judged on lasting association (replaces the S of v0.7 §2's edges and closure)

**What was wrong.** v0.7's family rule used S, the same association that sets the law's sign. Its running averages forget with α = 0.001, over about 1 000 steps. Closure held back 1 881 partner families in v0.7's arms, mostly because some other sound or object had S > 0 with a partner.

**What the design calculation shows** (`design-calcs.txt`, section 1). S was computed exactly as the world computes it, on the full scene schedule, 10 seeds, at every family computation from step 5 000.
- **A longer memory alone does not save closure.** With either α, a non-partner object–sound pair has S > 0 about 8–9 % of the time. A partner pair passes closure at S > 0 only 24 % of the time (α = 0.001) or 34.5 % (α = 0.0001).
- **A threshold alone does not either.** Under α = 0.001, chance positives reach S = 1.65 at the 99th percentile for those pairs, while domain C's pairs are as low as −0.34 at their 5th.
- **Together they separate.** Under α = 0.0001:

  | Pairs | S > 0 | 5th percentile | median | 99th percentile |
  |---|---|---|---|---|
  | partners | 100 % | 1.84 | 2.18 | 2.62 |
  | ring neighbours | 100 % | 1.30 | 1.64 | 2.11 |
  | domain C | 99.7 % | 0.59 | 1.02 | 1.57 |
  | ring opposites | 59.7 % | −0.21 | 0.05 | 0.60 |
  | cross (o_k, s_j) | 8.0 % | −2.87 | −1.56 | 0.51 |
  | between groups | 0.0 % | −2.93 | −2.50 | −0.83 |

  At a threshold of 0.5, a partner pair passes closure 87.5 % of the time, against 24 % in v0.7's terms.
- **A correction, disclosed.** Ring opposites are not negatively associated: their S sits near zero, and is positive 57–60 % of the time. v0.6 §1 assumed t ≈ −0.46 for them, and T7 used that value. T7 is a known-answer test of the law, so it stands, but the assumption did not describe the world.

**The change.**
- **S_L,** the *lasting association,* is the same statistic as S (v0.4 §1.2: bias-corrected averages of arrival traces, PMI, bounded to ±3, shrunk by evidence), with **α_L = 0.0001** in place of α. It is kept beside S as extra state. S is unchanged, and still sets the law's sign.
- **Associated,** for the family rule, means **S_L > 0.5**:
  - an edge needs a lock (§3) **and** S_L > 0.5;
  - closure: a candidate is tested only if no live sibling outside it has S_L > 0.5 with any member.
- **Why these values.** α_L averages over about 10 000 steps, about 15 recurrences of an object, so one coincidence is outweighed. 0.5 means co-arriving at e^0.5 ≈ 1.6 times chance. **Both were chosen from the calculation on this world's own schedule,** so they carry knowledge of the world's statistics (§7).

**CTRL keeps v0.3's rule.**

---

## 3. A phase lock is a steady phase difference (replaces the lock count for the family rule, for the v0.4 laws)

**What was wrong** (binding diagnosis, item 3). L gains 1 per step with cos(θᵢ − θⱼ) > 0.9 and loses 10 % per step without, so it reaches 50 only if more than about 83 % of co-active steps are counted locked.
- **A frequency mismatch is miscounted.** A coupled pair with mismatch Δω and coupling K settles at a steady offset ψ\* = arcsin(Δω/K). From Δω/K ≈ 0.44 (26°), cos ψ\* < 0.9, so a pair locked at a steady offset counts as never locked.
- **The leak punishes every relock.** Each time a pair relocks after one partner was active alone, about ten unlocked steps cut L by roughly two thirds.

Physically, phase locking means a *constant* phase difference, not a zero one.

**The change.** For each sibling pair, a **phase-locking value** Z_ij, a complex running average of e^{i(θᵢ − θⱼ)} over the steps when both are active:

  Z_ij ← (1 − λ) Z_ij + λ e^{i(θᵢ − θⱼ)}, with **λ = 0.02**, starting from Z = 0.

The pair is **locked** when **|Z_ij| ≥ 0.9.** A steady offset of any size gives |Z| → 1, and a brief relock lowers |Z| only a little. A pair drifting at Δω gives |Z| ≈ λ / √(λ² + Δω²): 0.41 at the typical mismatch of 0.044 rad per step.
- **Why these values.** λ = 0.02 is a window of about 50 co-active steps, like L's 50. 0.9 mirrors the old cos > 0.9. Starting from 0, a steady pair needs about 115 co-active steps to reach 0.9, in place of L's 50.
- **What it allows.** Two uncoupled concepts whose natural frequencies happen to differ by less than about 0.01 rad per step also count as locked. That is harmless here, because an edge also needs S_L > 0.5.
- **L is still computed** as before, and still reported as `pair_L`, but SUM and MAX no longer use it. **CTRL keeps v0.3's L-based rule.**

---

## 4. Checks (all must pass before any scored run)

| Check | What it tests | Passes if |
|---|---|---|
| **T1a, regression** | CTRL with v0.3's streams on seeds 100–109 | the v0.3 cluster counts, seed by seed, at linkage 0.3 |
| **T1b, no collapse** | SUM-FB+ on seeds 100–109 | at least 4 clusters at linkage 0.6, with 20 or more of the 28 pattern concepts alive, in at least 9/10 |
| **T2, the retina** | SUM-FB+, as in v0.5 | below 10 % |
| **T3, determinism** | SUM-FB+ | identical fingerprints |
| **T4a–d** | the metaphor measure and the tie rule | as in v0.6 |
| **T5, the sign** | as in v0.4 | unchanged (it failed in v0.7 through missing concepts) |
| **T6, T7** | the law, isolated | as in v0.7. The law is unchanged, so their numbers must repeat v0.7's exactly |
| **T8, no re-nesting** | on the T1b runs | as before |
| **T9a, the family rule on known answers** | hand-built siblings with given Z and S_L | (a) a locked pair with S_L = −0.5: no candidate; (b) a locked pair with S_L = 1, plus an unlocked third sibling with S_L = 0.8 to one member: held back; (c) the same with that sibling at S_L = 0.3, positive but below 0.5: tested; (d) a ring with neighbours at S_L = 1 and opposites at 0.3, all locked: one family of four; (e) CTRL keeps v0.3's rule |
| **T9b** | every node made in the T1b runs | at its making: members connected by edges (|Z| ≥ 0.9, S_L > 0.5); closed at S_L > 0.5; and d ≤ δ_c in every context. In 10/10 |
| **T10, the lock on known answers** (new) | two isolated oscillators under the law's phase update with fixed couplings, 2 000 steps | (a) coupled with Δω/K = 0.6 (a steady offset of 37°): |Z| ≥ 0.9 at the end, while v0.3's L stays below 50; (b) uncoupled with Δω = 0.044: |Z| < 0.9 at the end |

**T2−** is reported, not gating, as before.

---

## 5. Arms and measures

**Arms:** as in v0.7. CTRL-FB+, SUM-FB+, SUM-FB− and MAX-FB+; 10 seeds each (0–9); 50 000 steps. Outputs go to `results\stage2a-v08\`.

**The measures** are v0.7's, unchanged.

**New descriptive measures:**
- the step at which each partner pair is first bound;
- per partner pair: |Z| and S_L at the end;
- among the 56 cross pairs (o_k, s_j): how many have S > 0 at the end, and how many S_L > 0.5;
- the families refused by the new test, with their d;
- the deletion counts by kind (regular, ring, C).

---

## 6. Predictions by Milo's Claude (recorded 2026-11-27, 03:40 UTC, before any v0.8 code)

These are mine (Claude's). The thresholds carried over from v0.7 are unchanged.

- **G1, no collapse.** SUM-FB+ and MAX-FB+ ≥ 4 clusters at 0.6 in ≥ 8/10 seeds; CTRL-FB+ ≤ 2 in ≥ 8/10. *High* for SUM and MAX. **CTRL's half is not a prediction:** CTRL is unchanged, so it repeats v0.6 and v0.7 exactly (8/10).
- **G2, pairs bind.** In SUM-FB+, at least 6 of the 8 pairs are bound, in at least 7/10 seeds. *Medium-high.*
  - **For:** each of the three barriers is removed by its own change. Pairs are captured (v0.7: 8/10). Their S_L is well above 0.5 in the calculation (5th percentile 1.84). Closure passes about 87 % of the time. The new test passes about 99 % of families on v0.7's data.
  - **Against:** a pair can still be deleted before it binds, since the 2 000-step deletion window is unchanged. A pair can be captured late, or never. And |Z| needs about 115 co-active steps.
- **G3, max beats sum.** MAX-FB+ more clusters than SUM-FB+ in ≥ 6/10 paired seeds. *Low.* v0.7 gave exactly 6/10, and nothing here aims at it.
- **G4, feedback from above.** Mean E_t lower in SUM-FB+ than SUM-FB− in ≥ 8/10 paired seeds. *Low.* Nothing here aims at it.
- **G5, the rings keep their shape.** In SUM-FB+, both rings have neighbours closer than opposites, in ≥ 7/10 (a missing ring concept is a failure). *Medium-high.*
- **G6, pairs are captured.** In SUM-FB+, ≥ 7 of 8 pairs end closer than 0.6, in ≥ 8/10. *Medium-high.* A bound pair feels only its own members inside its node, so it should stay at d\*.
- **G7, families are of associates.** In SUM-FB+, no node mixes groups, in ≥ 9/10. *Medium-high.* Cross pairs clear S_L > 0.5 only about 1 % of the time in the calculation (99th percentile 0.51), and §1 refuses ties that lose something.
- **G8, new: concepts persist.** In SUM-FB+, all 28 pattern concepts are alive at the end, in ≥ 8/10 seeds. *Medium.* v0.7 managed it in 4/10. A concept that joins a node is kept for good, and §1 should let most groups become nodes, but the deletion rule is unchanged.
- **Q10, alignment, by the tie rule:** ≥ 6/10 SUM-FB+ seeds. *Medium-high.*
- **Q10, control:** min d(A → B) < min d(A → C), in ≥ 7/10 SUM-FB+ seeds. *Medium.* In v0.7 it passed in 5 of the 6 seeds where it could be computed. The others had a missing concept, which G8's change should prevent.
- **F4** is reported descriptively.

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

---

## 7. What is built in, and the holes

- **Built in:**
  - α_L = 0.0001 and the threshold 0.5. **Both were chosen from a calculation on this world's own scene schedule.** That is knowledge of the world's statistics, built into the family rule, and the most important concession in this version;
  - λ = 0.02 and |Z| ≥ 0.9, chosen to mirror L's window of 50 and the old cos > 0.9.
- **The holes:**
  - **The new test passes almost everything here,** so §2 does nearly all the selecting. The test only guards against ties that lose something.
  - **Two uncoupled concepts with nearly equal frequencies count as locked** (§3). The association threshold carries the selection.
  - **Still no regrouping,** and the deletion rule is unchanged: a concept can still be deleted before its family forms.
  - **The law's sign still uses the 1 000-step S.** So a coincidence still makes two concepts attract for a while, even though it can no longer tie them into a family.
  - **v0.6 §1's assumed value for ring opposites (t ≈ −0.46) was wrong** for this world (§2).
  - **CTRL is v0.3's code** throughout.
  - There are 10 seeds per arm.

---

## 8. Records and order of work

1. **Code:** `src\WorldOS2a8.cs`, a copy of `WorldOS2a7.cs` (as it is now, with the observer-only hooks) with §1, §2, §3 and §5. `WorldOS2a7.cs` stays unchanged.
2. **Scripts:**
   - `run\run-2a-v08-checks.ps1`, with `-Smoke`, which repeats the CTRL fingerprints against v0.3 and v0.7 and checks that the law's isolated motion is unchanged;
   - `run\run-2a-v08.ps1`.
3. **Long runs** are started as detached processes.
4. **Order:** the checks first, and if any fails, report it and run no arm. Then the arms, their scoring and the run log below. Nothing above the run log is changed after any v0.8 run.

## Amendment 1, recorded 2026-11-27 at 03:45 UTC, before any v0.8 code

**What prompted it.** Register item 10 (`REGISTER_carry-forward_2026-11-26.md`) arrived after §1–§8 were dated. It sets three methods, each of which failed once in an imported September session. This amendment answers item 10 and the register's earlier 2a items (1–3), accepting, changing or rejecting each with a reason. **No prediction, threshold or check of §4 and §6 changes.** What it adds are reading rules, descriptive measures, and one sensitivity sweep to run after the scored arms.

**Item 10.1: a quantity that rises by construction is not evidence. Accepted.**
- **Where it applies.** Under §1 the family test accepts nearly every family that reaches it. So the number of pairs bound (G2) could rise with time whether or not the *right* concepts are being tied.
- **The matched control:** **cross pairs bound,** the number of the 56 non-partner pairs (o_k, s_j) whose concepts share an ancestor, reported in every seed beside G2.
- **The reading rule.** G2's result counts as evidence that binding follows association only in the seeds where at most 1 of the 56 cross pairs is bound. Seeds that break this are named in the run log. G2's own pass or fail is scored as registered.
- **Also:** nodes made, family counts and the deletion counts are reported as counts, never as evidence by themselves.

**Item 10.2: a null at one parameter point is not an absence. Accepted.**
- **The reading rule.** The run log will not call a mechanism ineffective because a prediction failed at the scored constants. This covers G4 in particular: feedback from above has failed at one weight, 0.5, in every version whose arms were run (v0.5–v0.7), and that is not evidence that it never helps.
- **A sweep after the scored arms,** not scoring and not gating. α_L, the association threshold and λ were chosen from calculations, not from runs, so their sensitivity is tested one at a time around the scored point:
  - α_L ∈ {0.001, 0.0003, 0.00003};
  - the threshold ∈ {0, 0.25, 1.0};
  - λ ∈ {0.01, 0.05}.

  That is 8 settings × the 10 SUM-FB+ seeds, reporting pairs bound, cross pairs bound, mixed nodes and pattern concepts alive. It never rescores §6.

**Item 10.3: readouts from the same data are not independent evidence. Accepted.**
- **Which readouts share data:**
  - **G5 and Q10's alignment** both read the rings' geometry. They count as one line of evidence, not two.
  - **G6 partly follows from G2 by construction.** A bound pair inside its own node feels only its own members, so it is held at d\*. G6 is read as independent evidence only for unbound pairs, and the run log reports how many of G6's near pairs were bound.
  - **Q10's control depends on G8,** since a missing concept fails it.
- **What the scoring adds:**
  - the per-seed joint table of G2, G6, G7 and G8;
  - Pearson's r over the 10 SUM-FB+ seeds between pairs bound and pairs near.

**Item 1: can T2 be met by a quiet field? Accepted, descriptively.** T2's detail line also reports the mean activation of the live concepts over the same two windows, before freezing and after it. That shows whether the error falls because activity falls.

**Item 2: Cont_k as sets cannot see magnitude. Already handled, recorded.** Since v0.3's Amendment 2, the continuation distance compares activation *levels* with a normalized L1 distance, not sets, so it is count-aware. The loss item 2 describes does not apply to the test in use. One related blindness remains and is declared: §1's test reads only the 20-step imagined activations, nothing else about the field.

**Item 3: a relabelling check. Deferred, with a reason.**
- **Why the cheap version proves nothing here.** Relabelling the pattern sources consistently leaves this code's concept ids unchanged, because ids follow creation order.
- **What a real check would need:** an id-permutation layer, which is not cheap here.
- **The rules that do depend on index order,** declared instead:
  - MAX's tie to the lower id;
  - the order of components, which follows sorted ids;
  - Q10's tie rule, already made order-free in v0.6.

**The order of work** (§8) gains one step: after the scored arms and their run-log entry, the sweep of item 10.2, logged as a diagnosis.

## Run log (appended; nothing above it changed)

**2026-11-27, 03:52 UTC: code written, as in §8 and Amendment 1.** `src\WorldOS2a8.cs` is a copy of `WorldOS2a7.cs`, with its observer hooks. The scripts are:
- `run\run-2a-v08-checks.ps1` (`-Smoke`);
- `run\run-2a-v08.ps1` (`-SubDir` writes a code test elsewhere);
- `run\run-2a-v08-sweep.ps1`, Amendment 1's sweep.

α_L, the threshold, λ and the lock level are instance fields, so that the sweep can vary them. The scored runs use the registered values.

**03:55 UTC: smoke test** (`results\stage2a-v08\smoke.txt`). A code test only.

| Comparison | Result |
|---|---|
| CTRL on v0.3's streams against v0.3 | identical (A272D08720648BF1) |
| CTRL-FB+ against v0.7 | identical (1A8D8CA8C1ADA94E) |
| SUM-FB+ and SUM-FB− against v0.7 | both different, as they must be |
| the law's isolated motion (PairCoef at 18 points, DStar at 4) against v0.7 | identical |

The first compile failed on an unqualified name in T10. I qualified it, and the second compile passed.

**03:56 UTC: a code test of the arms and their scoring** at 1 500 steps, in `results\stage2a-v08\code-test\`. It only shows that every column parses and every scoring line prints. **Never scored.**

**03:57 UTC: checks started** as a detached process.

**2026-11-27, 04:18 UTC: checks** (`results\stage2a-v08\checks.txt`; 1 252 s). **15 pass, 0 fail.**

| Check | Result |
|---|---|
| **T6, T7** | identical to v0.7's numbers, as they must be (d\* to 4 decimals; 52 steps from 1.8; rings at 0.64 and 0.90) |
| **T9a** | all six known answers |
| **T9b** | no node broke §1–§3 at its making, in 10/10 |
| **T10** | a steady offset of 37°: \|Z\| = 1.000, while v0.3's L stays at 0.00; a drift of 0.044: \|Z\| = 0.417 |
| **T5** | 10/10, with 8 of 8 pairs positive and 28 of 28 object pairs negative in every seed (v0.7: 8/10) |
| **T2** | 0.45 % |
| **T1a, T1b, T3, T4a–d, T8** | pass. T1b has 12–17 clusters, with 26–28 of the 28 pattern concepts alive |

**Descriptive** (not gating):
- **T2's mean activation** (Amendment 1, item 1): 0.249 before freezing and 0.206 after. Activity falls by about a sixth, while the error falls to 0.45 %. So T2's pass is not explained by a quiet field.
- **Nodes:** 11–15 per T1b run (v0.7: 0–4). Every family that reached the new test, 11–15 per run, was made a node.
- **Mixed nodes:** 0–2 per run, in 9 of the 10 T1b runs. This is the T1b seeds, not the scored ones; G7 needs none in at least 9/10.
- **T2−:** 0.00 % for SUM-FB− and 0.22 % for MAX; CTRL 53.5 %, of a tiny error.

**04:19 UTC: the scored arms started** as a detached process, as §8 orders.

**2026-11-27, 04:18–04:48 UTC: the 40 scored arms, and their scoring** (`results\stage2a-v08\runs.txt`, `verdicts.txt`; per run also `arm<NAME>_seed<k>_pairs.csv`, with the node tree). **7 pass, 3 fail.** This version ran with every check passed and no departure.

| Prediction | Result | Detail |
|---|---|---|
| **G1, no collapse** | **pass** | SUM ≥ 4 clusters in 10/10 (12–20), MAX 10/10; CTRL ≤ 2 in 8/10, identical to v0.6 and v0.7 as declared |
| **G2, pairs bind** | **pass, 10/10** | pairs bound: 8, 8, 8, 8, 7, 8, 8, 8, 8, 8 (v0.7: 0/10). But see the reading rule below |
| **G4, feedback from above** | **pass, 8/10** | the first pass of G4 in any version. Several margins are small (0.004–0.007 in mean E) |
| **G5, the rings keep their shape** | **pass, 10/10** | |
| **G6, pairs are captured** | **pass, 10/10** | 8, 8, 7, 8, 8, 8, 8, 8, 8, 8 |
| **G8, concepts persist** | **pass, 8/10** | exactly at the threshold. Seeds 2 and 5 each lack one domain C concept at the end |
| **Q10, alignment** | **pass, 9/10** | seed 4 has 4 dihedral maps of 8 minimizers |
| **G3, max beats sum** | **fail, 5/10** | |
| **G7, families are of associates** | **fail, 2/10** | mixed nodes per seed: 0, 0, 2, 2, 1, 1, 1, 1, 1, 1 |
| **Q10, control** | **fail, 4/10** | seeds 2 and 5 have no d(A → C), because a C concept is missing. Of the 8 seeds where it can be computed, 4 pass |

**Amendment 1's reading rules** (not scores):
- **10.1, G2's matched control.** Cross pairs bound, per seed: 0, 0, 2, 6, 2, 2, 2, 2, 2, 2. **So G2 counts as evidence that binding follows association only in seeds 0 and 1.** In the other 8, cross pairs share an ancestor too.
- **What the node trees show about why** (`arm*_pairs.csv`):
  - **At the first level, the binding is right.** Partner pairs form nodes of their own, {o_k, s_k}, for 78 of the 80 pairs over the 10 seeds. Seed 2's pair 1 is bound only through a mixed node, and seed 4's pair 4 is unbound. Rings A and B, and usually C, form nodes of their own.
  - **The mixing is almost all one level up:** a node that ties two partner nodes together, e.g. N51{N29{o3, s3}, N43{o1, s1}} (seed 5), or three in seed 3. The cross pairs bound come from these nodes, two per tie.
  - **One first-level mix:** N48{o1, N44{o6, s6}} in seed 2.
  - **Why partner nodes associate is not measured.** A node's lasting association is estimated only from the history since the node was made.
- **10.3.** 78 of G6's 79 near pairs are bound, so G6 here follows mostly from G2, by construction. The one near pair that is not bound, seed 4's pair 4, is G6's only independent evidence of capture. r(pairs bound, pairs near) over the seeds is −0.11, uninformative, since both are nearly constant. G5 and Q10's alignment count as one line of evidence.
- **10.2.** G3's and the Q10 control's failures are at one parameter point. They are not read as showing that max never helps, or that the metaphor's control cannot pass.

**Descriptive:**
- **Nodes:** 11–14 per SUM-FB+ run. Every family that reached the new test was accepted; none was refused.
- **Deletions** (regular/ring/C): regular concepts 1–14 per run, rings 0–10, but **domain C 0–48:** 34 in seed 1, 48 in seed 2, 17 in seed 5, 21 in seed 6. C keeps cycling where its node was partial (e.g. N88{C1, C0} in seed 2).
- **F4:** 10–67 % of candidates deleted (v0.7: 43–81 %).
- **Partner pairs at the end:** mean |Z| 0.83–0.96 and S_L 2.21–2.32. They were first bound at a mean step of 3 900–9 800.
- **Cross pairs with S_L > 0.5 at the end:** 0–2 of 56, against 2–9 with S > 0.
- **Q10 under softmax(−2d²):** SUM 8/10 alignment and 6/10 control; SUM-FB− 7/10 and 7/10; MAX 1/10 and 9/10.

**What I read in this, for the record.** These are hypotheses, not findings.
1. **The three barriers are gone.** Binding went from 0/10 to 10/10, capture to 10/10, and the concepts persist.
2. **What remains is a second level.** Partner nodes, once made, can associate with each other and be tied into a node of nodes. G7 counts that as mixing. Whether it should count is a question for the design, not for this score. The likeliest cause is that a new node's association starts from a short history.
3. **Domain C still cycles in some seeds,** and that costs the metaphor's control its comparison in 2 seeds.

**Next, as Amendment 1 orders:** the sweep of item 10.2.

**04:50 UTC: the sweep of Amendment 1, item 10.2, started** as a detached process (`run\run-2a-v08-sweep.ps1` → `results\stage2a-v08\sweep.txt`). Not scoring.

**2026-11-27, 04:50–05:01 UTC: the sweep of Amendment 1, item 10.2, not scoring** (`results\stage2a-v08\sweep.txt`; 633 s). SUM-FB+, seeds 0–9, one constant at a time around the scored point. **It rescores nothing in §6.** For comparison, the scored point itself (α_L 0.0001, threshold 0.5, λ 0.02) gave: ≥ 6 pairs bound in 10/10, 2.0 cross pairs bound on average, no mixed node in 2/10, and all 28 concepts in 8/10.

| Setting | ≥ 6 of 8 bound | mean bound | mean cross bound | no mixed node | all 28 concepts |
|---|---|---|---|---|---|
| α_L 0.001 | 10/10 | 7.8 | 7.4 | 0/10 | 8/10 |
| α_L 0.0003 | 10/10 | 7.9 | 7.8 | 1/10 | 9/10 |
| α_L 0.00003 | 10/10 | 8.0 | 1.4 | 3/10 | 8/10 |
| threshold 0 | 10/10 | 7.7 | 5.6 | 1/10 | 10/10 |
| threshold 0.25 | 10/10 | 8.0 | 5.2 | 0/10 | 9/10 |
| threshold 1.0 | 10/10 | 8.0 | 0.4 | 8/10 | 9/10 |
| λ 0.01 | 10/10 | 7.7 | **0.0** | **10/10** | 9/10 |
| λ 0.05 | 10/10 | 8.0 | 8.4 | 0/10 | 10/10 |

**What it shows.**
- **Binding is robust.** At least 6 of 8 pairs are bound in every seed at every setting, so G2's pass is not a knife-edge of the chosen constants.
- **The mixing is not robust; it depends most on the lock's window.**
  - With λ = 0.01, a window of about 100 co-active steps, no node mixes groups and no cross pair is bound, in 10 of 10 seeds.
  - With λ = 0.05 it mixes in every seed.
  - A higher association threshold (1.0) also cuts it, to 2 seeds of 10.
- **The likely reading, not measured:** with a short window, two partner nodes that happen to stay in phase for a few dozen steps count as locked, and their short-history association does the rest.

**A caution for any v0.9.** These settings were compared on seeds 0–9, the scored seeds. Adopting λ = 0.01, or threshold 1.0, because of this table would fit the constants to those seeds. A v0.9 that changes them must be scored on fresh seeds (for example 10–19), with that stated in advance.
