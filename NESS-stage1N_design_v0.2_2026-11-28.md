# World OS, stage 1N: stage 1's world with a non-equilibrium steady state

*Design v0.2 · 2026-11-28 · written before any 1N code. It freezes the base layer's v0.1 (`NESS-base-layer_design_v0.1_2026-11-28.md`) for stage 1, with Milo's decisions (a), (b) and (f) of its §11b.*
- **The predictions in §8** are dated and must not be edited after any run.
- **Corrections** go in a new version.
- **The toy that validates the readouts** passed 8/8 on two seeds (v0.1 §7c).

---

## 1. The question

**Stage 1 asked** whether a coherence gate on offspring filters bad children without freezing the lineage. **Stage 1N asks the same question in a world where existing costs energy:**
- every organism pays upkeep to stay alive;
- energy arrives from a fixed source;
- a structure that cannot pay dissolves.

**Three things can change:**
1. **The main finding.** In stage 1 every arm got about 70 % faster by shortening its genome. Under a shared energy source, replication should be length-neutral (§3), so shortening should lose most of its advantage.
2. **The cost of the gate.** It was a cost in time. It becomes a cost in energy, and so a cost in population: a gated world should hold fewer organisms.
3. **Persistence becomes a measurement.** The maintenance factor M = ln(τ_persist / τ_relax) is defined for the first time, because τ_relax is now finite.

---

## 2. The world: stage 1's, plus the energy layer

Everything in stage 1's design v0.1 §2–5 holds unless changed here:
- the memory;
- the 24 opcodes and the costs by context;
- the ancestor;
- copy noise;
- confinement;
- the sandbox;
- the three gate arms.

**The energy layer** (the changes, all integer, so the ledger is exact):
1. **Quanta.** One time unit of instruction cost is Q = 100 energy quanta.
   - An instruction costs Q × its time cost: 100 or 200.
   - A sandbox run costs Q × its sandbox time.
2. **Each organism has a store,** an integer number of quanta.
   - The ancestor starts with **40 560** (1.2 × one replication in H).
   - At `divide`, the child receives **⌊½ × the parent's store⌋**, a transfer.
3. **Each round,** in this order:
   1. **Influx.** J_in = **243 139** quanta enter the world. They are split among living organisms by the source rule:
      - **S2 (arms N-A, N-B, N-C):** in proportion to code length. Organism i receives ⌊J_in · Lᵢ / C⌋, where C = Σ Lᵢ.
      - **S3 (arm N-A3):** equally, ⌊J_in / N⌋.

      In both, the remainder quanta go one each to organisms in scheduler order, from a pointer that advances every round. With no organism alive, the influx goes to the sink.
   2. **Upkeep.** Each organism pays Lᵢ × u(ageᵢ) quanta, with u(age) = u₀ + ⌊age / A⌋, u₀ = **5** and A = **47** rounds. So upkeep per cell rises by one quantum every 47 rounds of age. This is Milo's decision (b), aging, declared as a built-in.
   3. **Dissolution.** An organism whose store cannot pay its upkeep dissolves. Its code and child buffer are freed, and the rest of its store goes to the sink. Cause recorded: **exhaustion**.
   4. **Execution.** As in stage 1, each organism gets a slice of 20 time units. An instruction runs only if both the slice and the store can pay for it. Otherwise the organism stops for this round, and that instruction runs first next round.
      - **The sandbox (arms B and C):** its whole energy cost is charged to the parent when the gate runs. A parent that cannot pay waits, round by round, until it can.
4. **Other deaths, as in stage 1:**
   - **errors:** 50 errors;
   - **the reaper:** when an `alloc` cannot be met, the oldest organisms go.

   Each death is recorded with its cause. The reaper is expected to be rare (§3).
5. **Age** is counted in rounds since birth.
6. **The world clock** is unchanged: total time units spent on instructions and sandbox runs.
   - **Scaled to stage 1's generations** (§3): the context dwell is τ = **5 555 566** units, and the run length is **888 890 497** units.
   - Generations are measured and reported.
7. **With the layer off** (`Energy = false`), every rule above is skipped, and the world is stage 1's bit for bit (N-S2).

**The ledger, every round:** J_in = Δ(Σ stores) + Σ upkeep + Σ instruction energy + Σ sandbox energy + Σ leftovers at dissolution + influx to the sink. It is checked exactly (N-S1).

---

## 3. What the constants give (known math only)

**Source:** `run\calc-ness-1n-design.ps1` → `results\stage1N\design-calcs.txt`, run 2026-11-28 04:56 UTC.

**The model is mean-field.**
- An energy-limited organism earns (a − u(t)) · L per round, with a = J_in / C, and dies when u(t) reaches a.
- **So offspring per life = A (a − u₀)² / (2 c̄), with no L in it.** Replication is length-neutral [D, under the model].
- **At steady state** one offspring per life gives:
  - a* = u₀ + √(2 c̄ / A);
  - lifespan = √(2 c̄ A);
  - C* = J_in / a*.

| Case | c̄ (quanta per cell per child) | a* | Lifespan (rounds) | Occupancy C*/M | Organisms at L = 40 |
|---|---|---|---|---|---|
| A, context L | 427.5 | 9.28 | 200 | 0.40 | 655 |
| A, context H | 845 | 11.01 | 281 | 0.34 | 552 |
| B, context L, parent lived both | 1 700 (child + two sandbox runs) | 13.53 | 399 | 0.27 | 449 |
| B, context H, parent lived both | 2 117.5 | 14.51 | 445 | 0.26 | 419 |

**What follows:**
- **The budget (arm A, context L).** Upkeep is **77 %** of the influx, and instructions are 23 % (560 time units per round). The world is maintenance-dominated, as a non-equilibrium steady state should be.
- **Energy-limited organisms.** A young organism of length 40 earns 3.7 time units' worth per round, against a slice of 20. Length-neutrality holds up to L ≈ 468. Above that, the slice binds again.
- **The world clock.** About 655 organisms, against stage 1's 1 475 (ratio 0.444). τ and the run length are scaled by that ratio, to keep about 50 generations per dwell and about 8 000 per run.
- **Memory stays well under full** in every case (26–40 %), so the reaper should rarely act.

**Rounding:** the script uses A = 46.78, and the rules round it to 47 rounds. That moves the lifespan in L from 200 to 200.5 rounds, and a* by under 0.3 %.

**The model's limits, declared:**
- **A knife edge.** At steady state, the model's organism finishes its one child exactly as it dies. Real organisms have stores, discrete replications and noisy timing, so the world will find its own a*.
- **What tests the model:** N-S4 checks that it is close enough to use (20 %).
- **No evolution in the model.** Evolution changes c̄ (shorter or b-rich genomes), and with it a* and C*.

---

## 4. Arms and runs

| Arm | Source rule | Gate |
|---|---|---|
| N-A | S2 | none |
| N-B | S2 | world physics |
| N-C | S2 | inherited code |
| N-A3 | S3 | none (the source-rule control) |

- **Seeds:** 0–9 per arm. That is 40 runs.
- **Length:** 888 890 497 world time units each.
- **Paired with stage 1** by seed for H2, since stage 1 also used seeds 0–9.
- **Run time:** not known yet. It is measured by the plumbing test (§7) before the scored runs are scheduled.

---

## 5. Measures

Stage 1's measures 1–10 (its design §7), plus:
- **E1:** occupancy (code cells, and code plus buffers), every 10⁷ units.
- **E2:** deaths by cause (exhaustion, errors, reaper), per period.
- **E3:** upkeep as a share of all energy dissipated, per period.
- **E4:** the per-cell income a(t), against the mean-field a* of §3 for the current context.
- **E5:** lifespans: mean and distribution, per period.
- **E6, the maintenance factor M** (the NESS readout validated by TN6):
  - **τ_persist:** the mean lifespan over the last tenth of the run;
  - **τ_relax:** from a relaxation run started from the final state with the source cut (J_in = 0), the mean time until each organism alive at the cut dissolves;
  - M = ln(τ_persist / τ_relax).
- **E7:** the ledger residual, every round. It must be 0.

---

## 6. Checks (must pass before any scored run)

- **N-S1, the ledger.** The residual is exactly 0 in every round of a 1 % plumbing run of all four arms.
- **N-S2, regression.** With the layer off, the world reproduces stage 1:
  - S1–S3 pass;
  - S2's fingerprints are 92B17F0A… and 615CC294….
- **N-S3:** no store is ever negative.
- **N-S4, the model is usable.** A single-clone run at μ = 0 (arm A, context fixed at L) has:
  - an occupancy in its second half within 20 % of 0.40;
  - a mean lifespan within 20 % of 200 rounds.
- **N-S5, relaxation.** With the source cut, every organism dissolves within store / (u₀ · L) rounds. This is an upper bound, since aging only shortens it.
- **The checklist** (`TOOLBOX-AUDIT_substack_2026-11-28.md` §2.7):
  - determinism (N-S2's fingerprints, and a second run of the same seed with the layer on, bit-identical);
  - relabelling (organism ids follow creation order; no rule reads them);
  - a drive-only null (§9).

---

## 7. Order of work

1. **Milo's prediction slot** (§8) is filled or left blank.
2. **The code:** `src\WorldOS1N.cs`, a copy of `WorldOS.cs` with the layer behind `Energy`. `WorldOS.cs` is not touched.
3. **The checks N-S1 to N-S5,** and a 1 % plumbing test (not scored) for the run time.
4. **Then the scored runs,** with the run log appended to this design.

---

## 8. Predictions

### By Milo's Claude (recorded 2026-11-28 04:57 UTC, before any 1N code)

- **H1, a flux steady state.** Under S2 (N-A, N-B, N-C), the population never goes extinct (10/10 per arm). Occupancy stays below 80 % at every sample in the second half (10/10). Exhaustion causes at least 90 % of deaths over the run (≥ 9/10 per arm). *High; mostly by design.*
- **H2, length.**
  - In N-A, the final mean genome length is longer than stage 1 arm A's on the same seed, in ≥ 8/10 seeds. Stage 1 arm A ended around 20–25.
  - N-A3 (S3) ends shorter than N-A in ≥ 8/10 paired seeds.
  - *Medium.* Aging (decision (b)) is not in the length-neutrality argument's way: upkeep and income both scale with L at any age.
- **H3, maintenance.** M > 0 in every run (40/40). *High; by construction.*
- **H4, tracking.** In N-A, the b-fraction is higher at the end of each H dwell than at the end of the L dwell before it, in at least 70 % of pairs, in ≥ 8/10 seeds. *Medium.* This is stage 1's P2, in the new world.
- **H5, the inherited gate still erodes.** In N-C, fewer than half the sampled organisms still execute `gate` before `divide` at the end, in ≥ 7/10 seeds. *Medium.* The cost still falls on the parent, and the benefit is shared. This is stage 1's P5.
- **H6, the gate costs population.** The mean occupancy over the second half is lower in N-B than in N-A, in ≥ 9/10 paired seeds. *Medium-high.* §3 gives 0.27 against 0.40 in L, before evolution.
- **H7, the context moves the population.** In N-A, the mean occupancy over H dwells is lower than over L dwells, in ≥ 8/10 seeds. *Medium.* §3 gives 0.34 against 0.40, but tracking (H4) narrows the gap.

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

---

## 9. What is built in, and the known holes

- **Built in (mechanisms):**
  - the quanta and the ledger;
  - the source (S2 or S3);
  - upkeep with aging (u₀, A);
  - dissolution;
  - the endowment fraction ½.
- **Declared knowledge:** the constants were set by the mean-field model (§3), so they carry knowledge of the ancestor's costs. That is the same concession as 2a v0.8's.
- **Aging is a declared built-in.** It was chosen over a constant hazard. It makes the oldest die first, and it puts a lifespan into the physics.
- **A drive-only null** (the cymatics rule):
  - **The run:** an extra run of arm N-A with copy noise off (μ = 0), so no evolution.
  - **What it shows:** what the energy layer produces with no variation at all.
  - **How it is used:** H2, H4 and H7 are read against it. It is reported, not scored.
- **The length argument** depends on S2 sharing by code length. Child buffers do not collect energy, which is a declared choice.
- **The hard limits** of stage 1 remain:
  - one-generation sandbox;
  - no space;
  - fixed δ;
  - no sensing;
  - no parasites;
  - 10 seeds.

---

## 9b. Run log (appended; nothing above it changed)

**2026-11-28, 05:00–05:06 UTC: code written, checks run twice, 1 % plumbing test.**
- **Code:** `src\WorldOS1N.cs`, a copy of `WorldOS.cs` with the layer behind `Energy`. `WorldOS.cs` is untouched.
- **Script:** `run\run-stage1N-checks.ps1`.
- **Outputs:** in `results\stage1N\`. The first run's outputs are kept as `checks_run1_before-fix.txt` and `plumbing_run1_before-fix.txt`.

**Run 1** (source SHA-256 ACE48FB6…): **3 pass, 2 fail.**
- **Passed:**
  - N-S2: stage 1's fingerprints are reproduced exactly;
  - determinism with the layer on;
  - N-S5.
- **N-S3 failed:** stores reached −50 and −100. **A code bug.** An instruction was paid *after* it ran, so at `divide` the endowment halved the store first and the parent could go negative. The ledger still balanced (residual 0): the energy was conserved but spent from an empty store.
- **N-S4 failed narrowly:**
  - occupancy 0.397, which passes;
  - mean lifespan 242.6 rounds, against 200 ± 20 % (the limit is 240).

**The fix** (05:05 UTC): each instruction is now paid before it runs. That is what §2.3.4 says ("an instruction runs only if both the slice and the store can pay for it").

**Run 2** (source SHA-256 F3B042F3…): **5 pass, 0 fail.**
- **N-S2:** fingerprints 92B17F0AB83F3E6D and 615CC29412D8C8D5, the same as stage 1's.
- **Determinism, layer on:** fingerprint C8CCA97C7DD8C631, twice.
- **N-S4:**
  - occupancy **0.393** (model 0.40);
  - mean lifespan **235.4 rounds** (model 200).
  - **It passes, but only just, and only after a fix that changed the dynamics.** The first run failed it at 242.6. **Read it as: the mean-field model gets occupancy right, and underestimates lifespan by about 18–21 %.** Stores let organisms outlive the point where upkeep meets income.
  - Of 27 675 deaths, 205 were by the reaper, all early, during the first overshoot before the population settled.
- **N-S5:**
  - all 595 organisms of the cohort dissolved within the bound;
  - **τ_relax = 0.09 rounds;**
  - for the record, τ_persist = 236 and M = 7.92.
  - **What it shows:** organisms live hand to mouth, with almost no store, so cutting the source dissolves nearly all of them in the first round. M is large because τ_relax is tiny, not because they live long. H3 (M > 0) holds by construction, as declared.
- **N-S1 and N-S3:** ledger residual 0 and minimum store 0, in every round of the clone run and its relaxation.

**Plumbing test, not scored** (1 % of a run, seed 0, after the fix): every arm has ledger 0 and minimum store 0.

| Arm | Run time (s) | Rounds | Occupancy | Mean length | Deaths by exhaustion | Estimated full run |
|---|---|---|---|---|---|---|
| N-A | 4.2 | 13 314 | 0.347 | 39.5 | 94.8 % | 7 min |
| N-B | 2.5 | 11 418 | 0.264 | 39.7 | 98.7 % | 4 min |
| N-C | 3.9 | 12 965 | 0.362 | 38.2 | 94.4 % | 7 min |
| N-A3 | 3.6 | 12 530 | 0.371 | 22.9 | 97.6 % | 6 min |

**Disclosure.** These 1 % numbers bear on H1, H2 and H6. They were seen before the scored runs and before Milo's prediction slot was filled. The predictions (§8) were dated at 04:57 UTC, before any code. They are not edited.
- At 1 %, N-A3 is already much shorter than N-A (22.9 against 39.5), and N-B holds less than N-A (0.26 against 0.35). Both point the way H2 and H6 predicted.
- **The scored runs are 100 times longer,** so these are not results.

**Run time:** about 4–7 minutes per scored run, so 40 runs plus the drive-only null is about 4 hours on one thread. The scored runs are **not started**; Milo decides.

**2026-11-28, 05:12 UTC: the scored runs started** (Milo: "Yes, start them").
- **The runs:** 40 runs plus the drive-only null, 7 threads.
- **How:** a detached process (`run\run-stage1N.ps1`), which writes `progress.txt`, `runs.txt` and `DONE.txt`.
- **Milo's prediction slot** was left blank.
- **The source:** SHA-256 FC2F1A15…, which differs from the checked F3B042F3… only by the appended parallel runner `RunAll1N`. The checks were rerun on this exact source at 05:14 UTC: 5/5 again, with identical numbers and fingerprints (C8CCA97C7DD8C631). So the world's rules are the ones checked.
- **The scoring:** `run\score-stage1N.ps1` (SHA-256 4CBFAEF8…). It was written and hashed at 05:13 UTC, while the runs were running and before any scored output existed. It makes H1–H7 exact. Its only new definition, declared there, is H7's: the first 10 samples (the start-up) are left out.

**2026-11-28, 06:15 UTC: the runs finished and were scored.**
- **Completion:** all 41 runs finished, with no extinctions. The ledger residual was 0 and the minimum store 0 in every run.
- **Scoring:** the scoring script's hash was rechecked (4CBFAEF8…, unchanged) and the script was run once.
- **Verdicts:** **H1–H6 PASS, H7 FAIL (6/10).**
- **Write-up:** `results\stage1N\RESULTS_stage1N_2026-11-28.md`. Verdict lines are in `verdicts.txt`, and per-run lines in `runs.txt`.
- **H7, read against the drive-only null (as §9 planned).**
  - The null shows the context effect in the predicted direction: occupancy 0.330 in H against 0.367 in L.
  - Every evolved run's gap is smaller than that, with mixed sign.
  - Evolution removes the context's effect on population size. This happens even though the dominant genomes still replicate 1.4–2× more slowly in one context.
  - The mechanism is not known, and the null is one seed.
- **The predictions above are not edited.**

## 10. Welfare (protocol v0.1)

- **Caution level:** 0. There are no actions beyond self-copying, no self-model, no valence. The energy store is physics, and nothing in the world represents it.
- **Indicators measured:** persistent self-organization (M, E6). Unexpected self-model: not possible in this world (no internal model of anything), so it is recorded as "not applicable".
- **Stop conditions:** a containment breach (the world's code reaching outside its memory array). This is impossible by the confinement rule, and the host checks it anyway.
- **End of run:** state, results and records are kept.
- **On the dedicated machine** (decision (f)): only after N-S1 to N-S5 pass, and with the automatic pause in the job queue.

**Correction, appended 2026-12-06** (found while drafting an article): the 06:15 UTC entry above says the dominant genomes replicate "1.4–2×" more slowly in one context. Across the ten N-A seeds the ratio is **1.17 to 1.97** (see the correction at the end of `results\stage1N\RESULTS_stage1N_2026-11-28.md`). Nothing else changes.

**Correction 2 (2026-12-06, found while auditing the article): H7's mechanism is tracking, and the "1.2–2×" reading was misleading.** Descriptive, after scoring: `run/analyze-stage1N-tracking.sh` → `tracking.txt`.
- **Tracking is large, not small.** In N-A, the b-fraction rises by **0.17–0.27 on average per H dwell** (up to 0.96). §3's "a small rise" was wrong: I had looked at a single pair.
- **The population re-adapts to each context within the dwell.** Averaged over each context's own dwells, the median replication time in the current context is about the same in L and H: own-H / own-L = **0.85 to 1.23** (most near 1), against **1.95** in the no-evolution control.
- **The end-of-run snapshot misled.** §2's "the dominant genomes still replicate 1.2–2× more slowly in one context" compared tL and tH of the population present at the end. In 6 of 10 seeds that population was faster in the context *other* than the one it was in. In four of those six the last sample came 12–27 % of a mean dwell after a switch, and in the other two at 58 % and 69 %. So the snapshot often caught a population still adapted to the previous context.
- **The residual gaps follow the residual cost, seed by seed.** Spearman's ρ between the own-context cost ratio and the occupancy gap is **−0.915** (10 seeds). Where living in H stays costlier, H holds fewer cells, and vice versa.
- **So H7 failed because tracking closes the gap, not because something unknown decoupled population size from cost.** My prediction said tracking "narrows the gap"; it closes it. The verdict (FAIL, 6/10) stands as registered. This reading is post hoc and should be confirmed by a registered test (for example, the same worlds with tracking blocked).
