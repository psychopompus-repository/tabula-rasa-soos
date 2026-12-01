# World OS, stage 2a, design v0.4: a field law that does not see faces in clouds

**Recorded 2026-11-26, 06:40 UTC, before any v0.4 code.**

**What this version is.** It revises only stage 2a's **field law, checks, arms and predictions**. Everything else in v0.3 stays in force, including both of its amendments:
- the world (§2);
- the concept state and the step (§3), except the steps named below;
- families and consolidation (§4);
- the measures (§6);
- the holes (§8).

v0.3, its amendments and its run log are kept unchanged as the record of what failed.

**What it was designed after, disclosed.** v0.4 was designed after two things:
- the Amendment 2 smoke test;
- the failed T1 check of 03:10 UTC, in which the main law collapsed to one cluster in 9 of 10 seeds.

So v0.4 is not blind to stage 2a's data. What it has not seen is any run of *its own* law. Its predictions below are dated before its code.

**Where the fix comes from.** The diagnosis and the fix are taken from Milo's article on the danger of pareidolia (2026-09-27). Its points:
- A **normalized** coupling (softmax) gives every concept a fixed total amount of attraction to spend. Even when nothing nearby is related, the attraction goes somewhere, and that is pareidolia: seeing a face in a cloud. Phase locking and carry-over then made the error self-confirming.
- An **absolute** kernel, exp(−d²/2σ²), lets a concept with nothing related nearby feel almost nothing.
- **The crossover width** σ\* is linear in the distance d. Below σ\*, a faint resemblance at distance d stays under the noise floor.
- **Sum against max.** If faint resemblances are summed, many of them can pile up and cross the threshold together; in the article, 7 faint ones did. Taking the maximum avoids the pile-up, but it throws information away. Milo left this question open on purpose, so here it becomes two arms.

---

## 1. What changes in the step (v0.3 §3)

### 1.1 The kernel: absolute, not normalized (replaces step 5's role in the field)

For siblings i ≠ j, both in the sandbox:

  kᵢⱼ = exp(−‖xᵢ − xⱼ‖² / (2σ²)), with σ = 0.5.

- **Why σ = 0.5.** Two random unit patterns in ℝ¹⁶ sit at a typical distance d = √2. I want a coupling at that distance to stay below 5 % of the coupling at distance 0, which is 1. The article's crossover formula then gives:
  - σ\* = d / √(−2 ln 0.05) = 1.414 / 2.448 ≈ 0.578;
  - σ = 0.5 is just below that, with k(√2) = e⁻⁴ ≈ 0.018.
  - The 5 % is my choice. It is on the same scale as δ_c = 0.05. Milo's formula gives the form of the rule; the number is mine.
- **No habituation in the kernel.** In v0.3 the strength uⱼ = 1/(cⱼ + 0.1) sat inside the softmax, where only ratios mattered. In an absolute kernel it would set the overall scale.
  - After one step of activity, c = 1, so the scaled strength 0.1·u ≈ 0.09. In a long scene it falls to about 0.003.
  - Multiplied in, it would freeze all motion: about 10⁻⁵ per step.
  - So **habituation leaves the field law.** It stays where its job is: the side prediction and, through the error, the focus (§1.4).

### 1.2 The sign, set by history (new state)

Whether two concepts attract or repel is decided by whether they have **arrived together** more often than chance.

- **The arrival indicator:** bᵢ = 1 at a step if concept i received input that step (Iᵢ > 0 in step 2), and 0 otherwise.
  - For a node, bᵢ = 1 if any of its members has b = 1.
- **The arrival trace:** τᵢ ← 0.8 τᵢ + bᵢ. It is set to 0 when it falls below 0.01, so that only a few traces are non-zero at any step.
- **The running averages,** at rate α = 0.001 (a time scale of about 1 000 steps):
  - Pᵢ ← (1 − α) Pᵢ + α τᵢ, from the step concept i is created;
  - Pᵢⱼ ← (1 − α) Pᵢⱼ + α τᵢ τⱼ, from the step the later of the two is created.
- **Bias correction.** Both averages start at 0, so early on they are too small, and the product Pᵢ Pⱼ more so. Uncorrected, everything new would look associated: at 100 steps, by a factor of about 10, which is +2.3 in S. So each average is divided by 1 − (1 − α)ⁿ, where n is the number of steps it has run.
- **The association score** (the pointwise mutual information of the arrival traces):

  Sᵢⱼ = ln((P̂ᵢⱼ + ε) / (P̂ᵢ P̂ⱼ + ε)), with ε = 10⁻⁴, bounded to [−3, 3],

  then shrunk by the evidence, Sᵢⱼ ← Sᵢⱼ · mᵢⱼ / (mᵢⱼ + 100). Here mᵢⱼ counts the steps since both existed on which either of them received input.
  - **It starts at 0.** There is no sign until history gives one.
  - **It is symmetric:** Sᵢⱼ = Sⱼᵢ.

**Why arrival, not activation.** Activation is moved by the spread, and the spread follows the field. A sign built on activation would feed on itself, and that is one of the loops that collapsed v0.3. Arrival is set by the world alone.

**What the score should come out as**, worked out from §2's probabilities. These are expectations, not checks.

| Pair | Expected S | Force |
|---|---|---|
| object oₖ with its partner sound sₖ | ≈ +2.4 | attract |
| oₖ with another sound | ≈ −1.1 | repel |
| two objects (they never arrive together, only in the overlap between scenes) | ≈ −3 (the bound) | repel |
| neighbours on ring A (a₁a₂, …) or ring B | ≈ +1.75 | attract |
| opposites on a ring (a₁a₃, a₂a₄) | ≈ −0.5 | repel weakly |
| any two sounds of domain C | ≈ +1.1 | attract, all about equally |

So **the ring order is in S for A and B, and C is a clique.** That is exactly the difference Q10 tests.

**State, not weights.** The averages P are state, like v0.3's co-occurrence memory M. They are updated lazily, with the decay (1 − α)^Δt applied when a pair is next touched, so the cost is only the few pairs with a non-zero trace.

When a candidate is deleted, its averages are deleted with it.

### 1.3 The field moves (replaces step 8, and Amendment 1's form of it)

The contribution of j to i is

  cᵢⱼ = kᵢⱼ · tanh(Sᵢⱼ).

It is positive for concepts that have arrived together, negative for ones that avoid each other, and near zero for strangers or for concepts that are far apart. For each active concept i:

- **SUM arm:** xᵢ ← xᵢ + η Σⱼ cᵢⱼ (xⱼ − xᵢ), with η = 0.05.
- **MAX arm:** only two terms are used.
  - j⁺ = the j with the largest positive cᵢⱼ;
  - j⁻ = the j with the most negative cᵢⱼ;
  - xᵢ ← xᵢ + η [cᵢⱼ⁺ (xⱼ⁺ − xᵢ) + cᵢⱼ⁻ (xⱼ⁻ − xᵢ)].
  - Either term is dropped when it does not exist. Ties go to the lower concept id.
- **In both arms:**
  - j runs over i's active siblings;
  - the update is synchronous, using the previous positions;
  - afterwards, xᵢ is rescaled to length 2 if ‖xᵢ‖ > 2 (kept from Amendment 1).
- **Amendment 1's phase factor cos(θⱼ − θᵢ) is dropped from the motion.** Phase was what made co-active concepts attract one another regardless of history. Phase is kept for binding (§1.5).

**How fast a pair binds,** worked out from the law. Take two concepts at d = √2 with S = +2.4 (tanh ≈ 0.98). Their distance obeys dd/dt = −2η · 0.98 · d · e^(−d²/2σ²) while they are both active.
- From √2 down to 0.3 takes about **110 co-active steps.**
- A partner pair is co-active for roughly 3 600 steps of a 50 000-step run.
- The pull is weak at the start and speeds up as they close in: binding is a **nucleation**.

### 1.4 What else uses the coupling (steps 3, 6 and 9)

- **The spread (step 3)** uses only the positive contributions, and is not normalized up to a total of 1:

  spread_i = 0.2 Σⱼ cᵢⱼ⁺ aⱼ(t−1) / max(1, Σⱼ cᵢⱼ⁺), where c⁺ = max(c, 0).

  A concept with nothing related nearby receives almost no spread. This is the anti-pareidolia property applied to activation.
- **The side prediction (step 6)** keeps a normalized weight, because a prediction is an average:
  - w̃ᵢⱼ = kᵢⱼ uⱼ / (Σⱼ kᵢⱼ uⱼ + 10⁻⁹), with uⱼ = 1/(cⱼ + 0.1);
  - p^side_i = Σⱼ w̃ᵢⱼ rⱼ.

  This is where habituation acts. It shapes the error and the focus, and never the structure.
- **Phase coupling (step 9)** uses only the positive contributions, scaled the same way:

  θᵢ ← θᵢ + ωᵢ + 0.3 Σⱼ cᵢⱼ⁺ aⱼ sin(θⱼ − θᵢ) / max(1, Σⱼ cᵢⱼ⁺).

  - **What this implies:** the spread of natural frequencies is about 0.03 rad per step. To lock, a pair needs 0.3 c⁺ above that, so c⁺ > 0.15, which means d < 1.
  - **So families come second:** concepts first come close in the field, and only then can they lock in phase and form a family (§4).
- **Pair locks, families, consolidation and M** are unchanged from v0.3 (§4, Amendment 2).
- **The metaphor measure (§6)** is unchanged: W is softmax(4⟨xᵢ, xⱼ⟩) on the final positions.
  - It is a read-out, not a law.
  - T4 has already validated it.
  - Keeping it lets v0.3's Q10 thresholds be compared.

### 1.5 The random streams (replaces Amendment 1's "streams")

The paired comparisons (G3, G4) should face the same world. So each run now has three streams:
- **the world:** the scenes and the observation noise, seeded 1 000 003·(s + 1). It is identical in every arm for a given seed s;
- **the focus noise:** seeded 1 000 003·(s + 1) + 17·arm + 1;
- **new concepts** (θ and z): seeded 1 000 003·(s + 1) + 17·arm + 2.

Imagination keeps its own stream, as in Amendment 1. **The one exception is T1a,** which runs the v0.3 law with v0.3's single stream, so that it can reproduce v0.3 exactly.

**The arm numbers** used in the seeds are: CTRL-FB+ = 0, SUM-FB+ = 1, SUM-FB− = 2, MAX-FB+ = 3. T1b and T5 use arm 1 on seeds 100–109, so they share no run with the scored arms.

### 1.6 Points a coder would otherwise have to guess, fixed now

- **In imagination (§4),** S is frozen at its current value, and P, τ and m are not updated. Imagined input is not arrival.
- **The evidence count mᵢⱼ** is kept from per-concept arrival counters plus a sparse counter of steps on which both arrived: mᵢⱼ = (arrivals of i) + (arrivals of j) − (joint arrivals), all counted since the later of the two creations.
- **Pairs that are never touched** (both traces zero since creation) have P̂ᵢⱼ = 0, so their S is computed from the marginals alone.
- **The order within a step:**
  1. observe and recognize;
  2. update b, τ, P and m;
  3. compute S and c for the active sibling pairs;
  4. run the spread and activation, adaptation, the side and top predictions, the focus, the field motion, the phases and the locks, in v0.3's order.

  Every step uses the previous step's x, θ and a, so the update is synchronous.
- **CTRL** computes P and S as well, but does not use them. They consume no random numbers, so its trajectory is the v0.3 trajectory.

---

## 2. Checks (all must pass before any scored run)

- **T1a, the v0.3 law is still the v0.3 law** (a regression check). The CTRL law (v0.3 with Amendments 1 and 2, and its single stream) on seeds 100–109 gives the same cluster counts as the v0.3 run log, seed by seed: 1, 1, 1, 1, 1, 1, 1, 1, 2, 1.
- **T1b, no collapse under the new law.** The SUM law, with habituation and side inhibition on and FB+, on seeds 100–109.
  - **Counted over:** the pattern concepts that exist at the end (for each of the 28 patterns, its most often recognized live concept). At least 20 of the 28 must exist; a seed with fewer counts as a failure for that seed.
  - **Passes if:** at least 4 clusters of x (single-linkage at 0.3) in at least 9/10 seeds.
  - This replaces v0.3's "T1 off". The collapse of the old law is now T1a, already observed, rather than a separate "off" condition.
- **T5, the sign learns what the world contains** (known mathematics: the PMI of independent and of paired arrivals). On the same runs as T1b, at the end:
  - S(oₖ, sₖ) > 0 for at least 7 of the 8 pairs;
  - S < 0 for at least 90 % of the 28 object–object pairs;

  both in at least 9/10 seeds.
- **T2, the retina's test:** rerun exactly as in v0.3, with the SUM-FB+ law.
- **T3, determinism:** rerun exactly as in v0.3, with the SUM-FB+ law.
- **T4, the metaphor measure:** rerun unchanged. The code has not changed.

---

## 3. Arms and measures

**Arms:** 10 seeds each (0–9), 50 000 steps each.

| Arm | Law | Feedback from above |
|---|---|---|
| **CTRL-FB+** | v0.3 with Amendments 1 and 2, on v0.4's streams | on |
| **SUM-FB+** | v0.4, sum (main) | on |
| **SUM-FB−** | v0.4, sum | off |
| **MAX-FB+** | v0.4, max | on |

**The measures** are v0.3 §6's, plus:
- **clusters:** single-linkage at 0.3 over the existing pattern concepts, counted as in T1b;
- **S at the end** for every pair of pattern concepts.

**The time:** 40 runs, expected under an hour on 7 threads.

---

## 4. Predictions by Milo's Claude (recorded 2026-11-26, 06:40 UTC, before any v0.4 code)

These are mine (Claude's), with my confidence for each. v0.3's F1–F4 and Q10 were registered for a law that is now replaced. They are not scored on v0.4, except where restated below.

- **G1, no collapse.**
  - SUM-FB+ and MAX-FB+ each end with at least 4 clusters, in at least 8/10 seeds;
  - CTRL-FB+ ends with at most 2, in at least 8/10.

  *Medium.*
- **G2, pairs bind without a caregiver** (v0.3's F1, with a lower bar). In SUM-FB+, at least 6 of the 8 pairs are bound, in at least 7/10 seeds. *Low-medium:* binding needs the field to close in and then the phases to lock, and both have to happen in time.
- **G3, the pile-up.** MAX-FB+ ends with more clusters than SUM-FB+, in at least 6/10 paired seeds. *Low.* The history-set sign already makes most faint pairs repel, so there may be little left to pile up.
- **G4, feedback from above reduces the error** (v0.3's F3). The mean E_t is lower in SUM-FB+ than in SUM-FB−, in at least 8/10 paired seeds. *Medium.*
- **Q10, the metaphor by structure alone** (as re-registered in v0.3, on SUM-FB+):
  - **the alignment:** the minimizing map for d(A → B) is one of the 8 dihedral maps, in at least 6/10 seeds (chance is 8/24 per seed);
  - **the control:** min d(A → B) < min d(A → C), in at least 7/10.

  *Low.*
- **F4, consolidation discards noise:** reported descriptively, not scored. It was written for Amendment 2's earlier rule.

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

---

## 5. What is built in, and the holes

- **Built in:**
  - the co-arrival statistic. S is a learning rule, the pointwise mutual information, declared as such;
  - its constants α, ε, the bound of 3 and the evidence scale of 100;
  - σ = 0.5, from the formula with a 5 % criterion that I chose.
- **The holes:**
  - **The pull starts weak** (k ≈ 0.018 at a typical distance), so binding is a nucleation. Pairs whose patterns happen to start far apart may bind late, or not at all.
  - **First encounters are open.** A brand-new concept has S = 0 with everything, so it feels no force until history accumulates. There is no one-shot binding, as when a child links a word and a thing on first hearing.
  - **Strangers repel.** Concepts that never arrive together get a negative S, so in the field "never seen together" becomes "pushed apart". That keeps families apart, and it may also keep apart two things that belong together but are never met together. Whether that is right is a question for the metaphor stages.
  - **Sum against max is tested only in this world.** Its 8 pairs, 3 domains and noise sounds may not create enough faint resemblances to show the pile-up at all.
  - **One window.** P covers about 1 000 steps, so S forgets anything older than a few scenes. Long-term memory still sits in M and in consolidation.
  - There are 10 seeds per arm.

---

## 6. Records and order of work

1. **Code:** `world-os\src\WorldOS2a.cs`, extended so that it keeps the v0.3 law (CTRL) unchanged. The run scripts are `world-os\run\run-2a-v04-checks.ps1` and `run-2a-v04.ps1`, with outputs in `world-os\results\stage2a-v04\`. All are listed in `CODE-INDEX.md`.
2. **The checks** T1a, T1b, T5, T2, T3 and T4. If any fails, it is reported, and no arm is run.
3. **The arms,** and their scoring against §4.
4. **The run log** is appended below. Nothing above it is changed after any v0.4 run.

## Run log (appended; nothing above it changed)

**2026-11-26, 07:30 UTC: code written.**
- **One departure from §6, disclosed.** The code is a new file, `src\WorldOS2a4.cs`, rather than an extension of `WorldOS2a.cs`. It started as a copy, so the v0.3 file stays byte-identical as the record. The run scripts and the output folder are as named in §6.
- **Nothing in the law departs from §1.** One reading is made precise: the spread and the phase coupling use the previous step's contributions c, just as v0.3 used the previous step's weights.

**2026-11-26, 07:32 UTC: smoke test** (`results\stage2a-v04\smoke.txt`).
- **What it was:** a code test only, with no check, no scoring and no change to the law.
- **The regression:** the CTRL path on v0.3's streams gives v0.3's fingerprint, A272D08720648BF1, after 3 000 steps at seed 3. So CTRL is the v0.3 law.
- **Timing:** 2 000 steps of each v0.4 law take 4–5 s.

**2026-11-26, 07:35 UTC: the first check run was lost.** It was started in the background, and the session ended before it finished. It left no output and was not read.

**2026-11-26, 16:02 UTC: checks** (`results\stage2a-v04\checks.txt`; 1 021 s). **7 pass, 1 fail.**

| Check | Result | Detail |
|---|---|---|
| **T4a–c** | pass | unchanged |
| **T3** | pass | identical fingerprints |
| **T1a** | pass | CTRL reproduces v0.3's cluster counts in 10/10 seeds |
| **T1b** | pass | **the collapse is gone:** 12–20 clusters per seed, with 27–28 of the 28 pattern concepts alive |
| **T5** | pass, 9/10 | S comes out as worked out in §1.2: mean S ≈ +2.2 to +2.4 for partner pairs, ≈ −2.0 to −2.7 between objects |
| **T2** | **fail** | with the scene fixed and the focus frozen, the error falls only to 61.6 % of its level before freezing (it needs < 10 %) |

On T5: seed 106 had only 7 live object concepts, so 21 of the 28 pairs, all of them negative. That is under the 90 % of 28 the check counts, so seed 106 fails, which is why the result is 9/10.

**Consequence.** By §6, **no arm is run.** G1–G4 and Q10 stay unscored.

**16:04 UTC: a diagnosis of T2,** for the record only. It is not a check, nothing is changed, and it is not scored (`run\run-2a-v04-diagnose-T2.ps1`, `results\stage2a-v04\diagnose-T2.txt`). It is T2's freeze test, at seed 0, for several laws.

| Law | Error after freezing, as a share of before | Active concepts | Of which saturated (a > 0.95) |
|---|---|---|---|
| CTRL (v0.3 law) | 54–143 % of a tiny error, about 10⁻³ | 18–22 | all |
| SUM FB− | **6.3 %** | 4 | 2 |
| SUM FB+ | 61.6 % | 4 | 2 |
| MAX FB+ | 67.1 % | 4 | 2 |

What it shows:
1. **v0.3's T2 pass was an artefact of the collapse.** Under the v0.3 law every active concept sits at a ≈ 1, so there is no change to predict, and the error is about 10⁻³ before and after freezing. Repeated here, that law does not even show the drop.
2. **The new field settles.** Without feedback from above, the error falls to 6 % once nothing changes.
3. **The error that stays comes from the feedback from above.** As written in v0.3 §3 step 6, p^top_i = Σⱼ Mᵢⱼ aⱼ(t−1) / Σⱼ Mᵢⱼ − āᵢ is the expected *level*, averaged over every partner i has ever had, minus i's baseline. In a fixed scene most of those partners are absent, so it keeps predicting a fall that never comes. That is a flaw in the v0.3 design. The v0.3 law's saturation hid it, and the v0.4 law has exposed it.

Nothing is changed on the strength of this diagnosis. A fix would be a new version, v0.5, decided with Milo, with its predictions registered again.
