# World OS, base layer: a non-equilibrium steady state as the world's physics

*Design v0.1 · 2026-11-28 · for discussion, before any code.*
- **Nothing here changes:** stage 1's scored results, the 2a series (v0.9 is still pending, on fresh seeds) or any frozen design.
- **Not frozen yet:** the constants. The predictions in §9 are directions only. v0.2 freezes the constants and registers the predictions.

---

## 1. The question

**My principle:** thermodynamics is a must, and a non-equilibrium steady state (NESS) has to be an intrinsic part of the system, not a module added to it.

**Why, from my own work:**
- **My levels (Part I, 3 Oct).** An organism is L1 ∧ L2, carrying L3's architecture:
  - L1 is a NESS with an approximate boundary;
  - L2 is the closed-loop use of predictive information;
  - L3 is hereditary self-construction.

  Stage 1 aims at L3, and stage 2 moves toward L2. **L1 is nowhere in the OS.**
- **My definition of strong self-organization** (*Mind-Vocabulary v2*, 11 Oct, D3). A structure is maintained by flux when its maintenance factor is positive, M = ln(τ_persist / τ_relax) > 0, with entropy production σ > 0 and a boundary. Equilibrium structures have M ≈ 0.
  - **Under the present rules** [D, from the designs], a structure left without drive simply stays. A stage 1 organism that is no longer scheduled is a frozen string of code. A consolidated 2a concept with no input persists for good. So τ_relax is infinite, and by my own definition **nothing in the OS is dissipatively self-organized.**
- **Value is measured against continuity** (stage 2). But continuity costs nothing, so the measure has nothing pushing back.

**What this note does:**
- it states what I take from my thermodynamics work (§3);
- it proposes one physics for every stage (§4–5);
- it defines how a NESS is measured, not assumed (§6–7).

---

## 2. What exists now

- **Stage 1:**
  - **The costs:** each instruction costs 1 or 2 time units by context. The round-robin scheduler gives every organism 20 units per round, whatever it does.
  - **Death:** by the reaper (the oldest go when memory is full) or after 50 errors.
  - **The gate:** its sandbox time is charged to the parent. That is the only cost a structure ever pays for anything.
- **Stage 2a:**
  - **The budget:** none.
  - **Concepts:** created by the input, deleted by a time window if never consolidated, kept forever once consolidated.
  - **Phases:** they turn deterministically, θᵢ += ωᵢ + coupling, with natural frequencies ωᵢ = (2π/20)(1 + 0.1 zᵢ).
  - **Positions:** they move by symmetric pairwise pulls.

---

## 3. What I take from my own work

Labels: [D] derived or known; [N] numerically verified; [S] hypothesis or reading; [−] not established.

1. **Openness** [D]. An isolated system relaxes to equilibrium, and every NESS decays. A NESS needs sustained exchange: a source and a sink (*Relative coherence and thermodynamics*, 5 Oct; my 11-19 import note, I11).
2. **A current, not a slope** [D][N]. A system that is only driven downhill (a gradient drive) has zero maintenance cost, so all of its dissipation is the cost of change. My T1 run (2026-11-19, `theseus\NessT.cs`) found exactly that for Part 2's experiment. A NESS needs a steady current, i.e. broken detailed balance: a through-flow from source to sink, or a rotation. T3, the genuine NESS test, was never run.
3. **Maintenance against change** [D]. Entropy production splits into σ = σ_hk + σ_ex (Hatano–Sasa 2001; Esposito–Van den Broeck 2010):
   - the housekeeping part keeps a steady state;
   - the excess part pays for changing it.

   The gate rules change, and maintenance rules persistence [S].
4. **Persistence is a lifetime** [D]. For a process that can be killed, the quasi-stationary law has a decay rate θ, and the mean lifetime is 1/θ (Collet, Martínez & San Martín 2013). My correspondence 𝒞 = exp(−∫κ) has κ as a hazard rate, which is the same kind of object [S, as a unification].
5. **The maintenance factor** M = ln(τ_persist / τ_relax) (11 Oct, D3). It is the test that a structure is held up by flux. Equilibrium structures have M ≈ 0.
6. **Memory has a price** [D]. ⟨W_diss⟩ ≥ k_BT (I_mem − I_pred) (Still, Sivak, Bell & Crooks 2012): what is kept but does not predict is paid for in dissipation.
7. **Fire and food** [S] (*Entre la entropía y la coherencia*, 12 Sep). The same energy can sustain a structure or destroy it. So "more energy" is not a value. An interaction's consequence is a vector: constraints kept, continuations, horizon entropy and persistence.
8. **Free energy is a description, not an objective** [D] (Part I §5; 11 Oct D3(b)).
   - Every NESS with a smooth steady density already has the form f = (Q − Γ)∇ℑ, with ℑ = −ln p_s. A free-energy description therefore comes with the NESS automatically.
   - Writing F, a surprisal to minimize, or a set point into the law is a target term. Under D3(b), that would mean the pattern was built in, not self-organized.
   - Minimizing prediction error is also a dark room (register item 1).
   - **So the law gets none of them.**
9. **A pattern in a NESS is not yet organization** [D][S] (Part I §2–4; *Cymatics*, 9 Sep). A star has L1, and Faraday waves are NESS patterns. The NESS is the substrate, not the discriminant. Whatever the OS builds on it still has to pass the history tests: the same present with a different history, and the drive-only null.
10. **Closure is more than energy** (11 Oct D8; 12 Oct: "docking to recharge … maintains energy or components, not a closed set of constraints"). Constraints are closed when each is produced by processes that the others channel. A NESS gives M > 0. Closure is what separates a cell from a flame.

---

## 4. The mechanism

Under my governing principle, the system gets mechanisms only. Everything in this section is built in. The processes hoped for are listed separately in §10, each with its test.

### 4.1 One conserved quantity

**Energy E** is counted in integer quanta in stage 1, so that the ledger is exact.

**It flows in one direction:** it enters only from a **source**, is held in the **stores** of structures, and leaves only to a **sink**. Every round:

  J_in = Δ(Σ stores) + Σ upkeep + Σ action costs + Σ leftovers at dissolution.

This is checked exactly (§8, N-S1). It is the first law of the world. The world has no other way to create or destroy energy.

### 4.2 Upkeep

- **Every structure pays to exist,** every unit of time, in proportion to its size.
- **A structure that cannot pay dissolves.** Its parts are freed, and its leftover store goes to the sink.
- **Dissolution by exhaustion** replaces the reaper as the main death in stage 1, and the time window as the deletion rule in stage 2.
- **This is what makes τ_relax finite.** Cut the source, and every structure dissolves within (its store) / (its upkeep).

### 4.3 Action costs

What a structure does costs energy. In stage 1:
- **An instruction's energy cost equals its time cost:** 1 or 2 by context. The time slices stay, so CPU time and energy are both limits.
- **The gate's sandbox is charged to the parent,** as now.

### 4.4 The source rule: the choice with the largest consequences

Three options, with what follows from each [D, from the rules]:

| Rule | Income of an organism of length L | What limits the population | Who dies |
|---|---|---|---|
| **S1, light per area:** a fixed influx per memory cell; energy falling on free cells is lost | ∝ L | space | mostly the reaper, as now |
| **S2, a fixed total power shared by area:** a = J_in / (occupied cells) per occupied cell | ∝ L | energy | mostly exhaustion |
| **S3, an equal share per organism** | independent of L | energy | exhaustion; favours short genomes |

**Under S2, the carrying capacity** follows from the energy balance at steady state [D]:

  occupied cells* ≈ J_in / (u + s*),

with u the upkeep per cell per round, and s* the spending per cell per round at the replacement birth rate. J_in is chosen so that space rarely binds (occupancy well under 100 %).

**Why the rule matters for stage 1's main finding** [D, from the rules]. In stage 1 every arm became about 70 % faster by shortening its genome.
- **Under S1 or S2, energy-limited replication is length-neutral.** An organism of length L earns (a − u)·L per round and needs about c̄·L per replication, with c̄ ≈ 4.3 quanta per cell in L and 8.5 in H for the ancestor (171/40 and 338/40). Its period is then ≈ c̄ / (a − u) rounds, independent of L.
  - **The condition:** this holds only while the organism can spend what it earns, (a − u)·L ≤ 20 per round. A long organism earning more than its time slice allows is time-limited again.
- **Under time limits alone,** as now, the period ≈ c̄·L / 20 rounds, proportional to L.

**Recommendation:** S2 as the main rule, and S3 as a control arm. S3 isolates the effect of the source rule on the shortening result.

**A hole S2 creates: turnover.**
- **The problem:** with an equal income per cell, the population can settle where nobody earns a surplus. Then births stop, nobody dies, and evolution stalls in a frozen steady state.
- **Turnover needs a death that is not the reaper.** The options:
  - (i) a small constant dissolution hazard per round (accidents);
  - (ii) upkeep that rises with age (damage);
  - (iii) a fluctuating source (seasons). That adds environmental structure beyond the synonym costs.
- **Recommendation:** (i), the smallest addition. The reaper stays as the fallback when space is full, and its share of deaths is reported.

### 4.5 Later variant: a source the lineage can damage

**The mechanism:** a renewable pool with a tipping point. Harvest above a rate collapses its regeneration.

**Why:** this is the world my *What Lasts* §4.2 needs.
- An anchor did not prevent evolutionary suicide there.
- Only a forward model of the lineage's own impact, run far enough ahead, did.

It is also stage 1's later forward check ("needs an environment the lineage can change"), and the "world the system can damage" of Alisha's Phase 4. Not in stage 1N.

### 4.6 Later variant: fire

**The mechanism:** energy that arrives above a declared intensity damages structure. It dissolves cells, or deletes concepts, where it lands.
- **What it is:** physics, not a preference. "Fire is bad" is nowhere in the law.
- **What it makes testable:** whether anything comes to avoid it. That is my first-repulsor question (register item 9), made physical. Its consequence vector can be measured directly (§3.7).
- **A condition:** a welfare protocol before it is used (audit §2.5). Now written: `WELFARE-PROTOCOL_v0.1_2026-11-28.md`. Fire is caution level 1 at least, and needs that protocol's stop thresholds and a statement under its P2 before any run.
- Not in stage 1N.

---

## 5. Where the layer enters each stage

### 5.1 Stage 1N: the first world test, and the cheapest

- **The rules:** §4.1–4.4 (S2, plus S3 as a control), applied to stage 1's world.
- **The code:** a new file, `src\WorldOS1N.cs`. `WorldOS.cs` is not touched.
- **With the layer switched off,** the run must be bit-identical to stage 1 (N-S2).
- **Arms:** N-A, N-B and N-C (stage 1's three gate arms under S2), plus N-A3 (arm A under S3).
- **Constants to fix in v0.2,** by a design-calculation script (known math only, kept in `run\`):
  - J_in;
  - the upkeep u;
  - the hazard;
  - the child's endowment (half the parent's store at `divide`, a transfer that conserves energy);
  - the ancestor's starting store.
- **Report by generations as well as world time.** Energy-limited organisms replicate more slowly per round.

### 5.2 Stage 2 (2a-N): after 2a v0.9 is scored

These changes apply to SUM and MAX only; CTRL stays unchanged:
- **Each concept has a store eᵢ.** It is state, not a weight.
- **The source is the input,** and nothing else. Each observation step brings E_obs, deposited into the concepts it activates in proportion to their input Iᵢ (the match times the focus gain). Energy no concept claims goes to the sink.
- **Upkeep:** u₀ per step to exist, plus u₁·aᵢ for activity, with u₀ ≪ u₁.
  - A concept that is never active lasts eᵢ/u₀ steps. Its store is an integral of past use.
  - So a rarely seen concept with a long history survives long gaps [S]. This is the seed bank of *What Lasts* (long-run frequencies, not recent ones) arising from physics, not from a rule.
- **Dissolution at eᵢ = 0 replaces the 2 000-step deletion window.**
  - Consolidation still decides what joins the long-term organization. It no longer protects a concept from dissolving.
  - Long-term memory pays its way. That puts the price of §3.6 into the law, and gives forgetting a physical reason instead of the delete-and-recreate cycling of v0.7 and v0.8 [S].
- **Nodes:** no store of their own in v0.1. A node lives while at least two of its members do. Whether members share energy is a v0.2 decision.
- **Imagination** (the consolidation tests): free in v0.1, and declared as free. Whether thinking costs is a v0.2 decision.
- **A quiet world starves the field** [D, by construction]. Under v0.8 a field without input keeps everything forever. Once the system can affect its own input (2b), a dark room has a cost.

**An optional arm, PH-T: phase noise with the Einstein relation** (D = T × mobility). It is a separate arm because it changes the law that took eight versions to stabilize. With it, entropy production is defined for the phases [D]:
- **A free rotor** with natural frequency ω has σ = ω²/D.
- **A coupled pair's relative phase** ψ follows dψ = (Δω − 2K sin ψ) dt + noise, with diffusion D_ψ = 2D (Adler's equation):
  - **Drifting (|Δω| > 2K):** the current is √(Δω² − 4K²)/2π. At small noise, σ_rel ≈ Δω √(Δω² − 4K²) / D_ψ.
  - **Locked (|Δω| < 2K):** the relative current falls to the rare noise-driven slips, and σ_rel with it.
- **Reading** [S]: binding by synchrony is where a pair's relative motion stops dissipating, while the pair as a whole keeps turning and stays a NESS.

### 5.3 Stage 2b: the body

**The body is the first structure whose store the world drains directly.** The world refills it only through specific events ("food"). This is where my PP article's bridge enters: "regulation of a body with something at stake" (22 Oct §3.4).

**No set point is declared.** Exhaustion is physics. Whether a drive or a valence emerges is a process to test.
- Register item 14 (Keramati & Gutkin, a declared set point) stays as the alternative.
- The two should be compared, because a declared set point is a target term under D3(b).

### 5.4 Stage 2c: the hub

**The hub pays upkeep for what it holds.** That is the whole field, so it is the most expensive structure.

**Its value is tested** by the persistence it adds to the field minus its own cost, by ablation (register items 8 and 11).

### 5.5 Stage 4: emotion

Its hypotheses need the store. They come from *What Lasts* §5:
- valence may track the rate of loss κ;
- feelings may break ties between incomparable options;
- fear may be a shift toward worst-case weighting.

See the audit, §2.4.

---

## 6. Readouts: the observer's measures

Free energy, entropy and boundaries enter here, as measurements, never as the system's objective.

| # | Measure | Where | Note |
|---|---|---|---|
| O1 | The ledger | everywhere | a check (N-S1) |
| O2 | Throughput J, and export per structure | stage 1N, 2a-N | **No σ in stage 1.** Its dynamics contain no temperature, so calling throughput "entropy production" would need a temperature the world never reads. σ is reported only where the dynamics are stochastic with the Einstein relation: the toy (§7) and the PH-T arm |
| O3 | Maintenance factor M = ln(τ_persist / τ_relax), per class of structure | all | τ_relax from relaxation runs: restart from a saved checkpoint with the source cut. Under today's rules τ_relax = ∞, so M is undefined there |
| O4 | Lifetimes and hazards: Kaplan–Meier survival, hazard κ(t) | all | the hazard is the κ of 𝒞 = exp(−∫κ) (§3.4) |
| O5 | Maintenance against change | toy exactly; worlds by proxy | **Proxy** [S]: the dissipation rate in quasi-steady stretches, against the extra after each context switch |
| O6 | The memory price, I_mem − I_pred | 2a-N | **An estimator with its bias stated** (my V2E lesson: E1a was the estimator's own bias) |
| O7 | Boundary screening ς = I(μ;η \| b)/I(μ;η) | 2b on | once a partition (μ, s, a, η) exists |
| O8 | R_loop by the marginal-preserving cut; I_pred | 2b on | **The L2 test, by intervention:** my V2b ladder applied to Part I's open "agency index" |
| O9 | Closure K; lineage axes A and f | stage 1N on | **In stage 1 the constraints can be listed exactly.** Copying is done by the world-supplied `copy` instruction, so A < 1 by construction [D] |
| O10 | Weak self-organization (D3): locality, no target term, no central controller (a clamp test) | for any pattern a stage claims | the governing principle as a test |

---

## 7. The toy first: known answers before any world

**What the toy is:** the T3 of my 11-19 note, widened. It validates O2–O5 against exact answers before they are used anywhere:
- **TN1, a 3-state ring** with rates 2 and 0.5: σ = 2.0794. Grouped as {0,1}|{2}, σ = 0 exactly (Part 2 §2.1).
- **TN2, a free noisy rotor:** σ = ω²/D.
- **TN3, an Adler pair:**
  - drifting, σ_rel → Δω √(Δω² − 4K²)/D_ψ as the noise falls;
  - locked, σ_rel is limited by the slip rate, compared with its Kramers estimate.
- **TN4, a one-dimensional gradient drive:** σ_hk = 0. This reproduces T1 (`NessT.cs`).
- **TN5, a killed ring or OU process:** 1/θ from the generator's principal eigenvalue, against the simulated mean lifetime.
- **TN6, M on a structure whose τ_relax is known in closed form.**

**The code** goes in `src\` with its scripts in `run\`, per my rule that all code is saved in the project.

### 7b. The toy's exact answers and tolerances

*Registered 2026-11-28 04:05 UTC, before any toy code, on Milo's choice of the toy as the next step. Units: k_B = 1, mobility 1, so the temperature equals D.*

**Each check, with its exact answer and its pass condition:**

| Check | Setup | Exact answer | Estimator | Pass |
|---|---|---|---|---|
| **TN1a** | 3-state ring, rates 2 forward and 0.5 back; Gillespie run to T = 10⁵ | σ = 3 × ½ × ln 4 = **2.0794** | σ̂ = (1/T) Σ over jumps of ln(k_fwd/k_rev) | within 3 % |
| **TN1b** | the same run, observed only as {0,1} \| {2} | σ = **0** (a stationary two-state chain satisfies detailed balance) | σ̂_c = (1/T)(n_AB − n_BA) ln(n_AB/n_BA), from the observed switches | \|σ̂_c\| < 0.02 |
| **TN2** | free rotor dθ = ω dt + √(2D) dW, ω = 2π/20, D = 0.05; Euler, dt = 0.01, T = 10⁴ | σ = ω²/D = **1.9739** | σ̂ = ω Δθ_unwrapped / (D T) | within 3 % |
| **TN3, two cases** | Adler pair: dψ = (Δω − 2K sin ψ) dt + √(2D_ψ) dW, K = 0.02, D_ψ = 0.002, dt = 0.01, T = 10⁵. **Drifting:** Δω = 0.1. **Locked:** Δω = 0.03 | the stationary current (derived here from the steady Fokker–Planck equation, with V(ψ) = −2K cos ψ − Δω ψ): J = D_ψ (1 − e^(−2πΔω/D_ψ)) / ∫₀^{2π} dx ∫ₓ^{x+2π} dy e^{(V(y) − V(x))/D_ψ}, and σ = J · 2πΔω / D_ψ, by quadrature | σ̂ = [Δω Δψ + 2K (cos ψ_T − cos ψ₀)] / (D_ψ T), the medium entropy of the run | **Drifting:** within 5 % of the exact σ; also, the exact J is within 10 % of the deterministic limit √(Δω² − 4K²)/2π = 0.014587. **Locked:** \|σ̂ − σ\| < 1 % of the free rotor's Δω²/D_ψ |
| **TN4** | gradient drive, U = x⁴/4 − x²/2, D = 0.3; Euler, dt = 0.005, T = 2 × 10⁴ | σ = **0** in steady state (zero current) | σ̂ = −ΔU / (D T) | \|σ̂\| < 0.01 |
| **TN5** | Ornstein–Uhlenbeck dx = −x dt + √(2D) dW, D = 0.3, killed at \|x\| ≥ 1.5, started at 0; 4 000 walkers, dt = 2 × 10⁻⁴ | the mean lifetime T(0) = (1/D) ∫₀^a dy e^{y²/2D} ∫₀^y dz e^{−z²/2D}, by quadrature | the mean of the simulated lifetimes | within 5 % (Euler's exit detection overestimates slightly) |
| **TN6** | a store e, starting at 10, capped at 20. Per step: Poisson(λ) income, then upkeep 1; it dissolves at e < 0. Driven: λ = 0.9. Source cut: λ = 0 | τ_relax = **11** steps (the store pays 10 steps, and dissolves at the 11th); τ_persist from the absorbing Markov chain's expected hitting time (a linear solve); M = ln(τ_persist / τ_relax) | the means of 20 000 driven runs and 1 000 cut runs | M within 3 % |

**If a check fails,** the estimator or the code is wrong, not the physics. A failure is reported as it is, and the estimator is not used until the cause is found.

### 7c. Run log (appended; nothing above changed)

**2026-11-28, 04:04–04:06 UTC. TN1–TN6 run on seeds 1 and 2: 8 of 8 checks pass on both.**
- **Order:** the tolerances above were written before the code existed.
- **Files:**
  - code: `src\NessToy.cs` (SHA-256 CA5E330B…F361A);
  - run script: `run\run-ness-toy.ps1`;
  - outputs: `results\ness-toy\toy-checks_seed1.txt` and `_seed2.txt`.

| Check | Exact | Seed 1 | Seed 2 |
|---|---|---|---|
| TN1a, ring σ | 2.0794 | 2.0904 (+0.5 %) | 2.0782 (−0.1 %) |
| TN1b, coarse σ | 0 | 0 | 0 |
| TN2, rotor σ | 1.9739 | 1.9908 (+0.9 %) | 1.9806 (+0.3 %) |
| TN3, drifting σ | 4.5872 | 4.5860 (−0.03 %) | 4.5901 (+0.06 %) |
| TN3, locked σ | 0.00309 | 0.00194 | 0.00006 |
| TN4, gradient σ | 0 | −0.0001 | +0.00004 |
| TN5, mean lifetime | 22.028 | 22.644 (+2.8 %) | 22.230 (+0.9 %) |
| TN6, M | 2.2499 | 2.2550 (+0.2 %) | 2.2533 (+0.1 %) |

**For the drifting pair,** the exact current is within 0.1 % of the deterministic limit (0.014601 against 0.014587).

**What the passes do and do not show:**
- **The estimators are sound where they will be used.** σ by medium entropy (TN1a, TN2, TN3-drifting) and M by a relaxation run against a persistence run (TN6) agree with the exact values to well under the tolerances.
- **TN1b holds by construction.** On a ring, entries into and exits from {2} alternate, so their counts can differ by at most 1. It checks the code's bookkeeping, not an estimator.
- **The locked case passes only the absolute test.** About 3 slips are expected in the run (J·T ≈ 3.3), so the estimate is limited by counts: 0.0019 and 0.00006 against 0.0031. **So in the field (PH-T), a locked pair's σ cannot be resolved from a run of this length.** It is read as "near zero, below the run's resolution", or computed from the quadrature with measured Δω and K.
- **TN5 shows Euler's exit bias** (+0.9 % to +2.8 % at dt = 2 × 10⁻⁴). Lifetimes in the worlds are counted in discrete steps, so they have no such bias, but continuous-time estimates should state it.

**Welfare** (protocol v0.1): level 0. The toy has no structures that act, model themselves or carry a store they can defend.

---

## 8. Checks for stage 1N (must pass before any scored run)

- **N-S1, the ledger is exact every round.** It uses integers, so the identity of §4.1 has no tolerance.
- **N-S2, regression.** With the layer off, the run is bit-identical to stage 1: S1–S3 pass, and S2's fingerprints 92B17F0A… and 615CC294… are reproduced.
- **N-S3, no store is ever negative.**
- **N-S4, capacity.** A single clone with no mutation settles at the occupancy of §4.4's formula, within 10 %.
- **N-S5, relaxation** [D]. With the source cut, every organism dissolves within its store / (u·L) rounds.
- **The audit checklist** (`TOOLBOX-AUDIT_substack_2026-11-28.md` §2.7): determinism, relabelling, selector symmetry, the drive-only null and an operating-point sweep.

---

## 9. Provisional predictions

**By Milo's Claude, 2026-11-28 01:45 UTC, before any code.** Directions only; v0.2 adds the thresholds and registers them.

- **H1, a flux steady state.** Under S2 the population plateaus below 80 % occupancy, and exhaustion causes most deaths. *High; mostly by design.*
- **H2, length.** Under S2, genomes shorten less than in stage 1, paired by seed. Under S3 they shorten at least as much. *Medium.*
- **H3, maintenance.** Organisms have M > 0 under S2. *By construction; check-like.*
- **H4, tracking survives.** The b-fraction still tracks the context (stage 1's P2) under S2. *Medium.*
- **H5, the inherited gate still erodes** (stage 1's P5) under S2. Its cost still falls on the parent, while the benefit is shared. *Medium.*
- **H6, 2a-N.** The delete-and-recreate cycling of pattern concepts falls, because a concept's store carries it across gaps. *Medium-low.*
- **H7, 2a-N with PH-T.** The relative σ of bound pairs is lower than that of unbound co-active pairs. *High: Adler's mathematics predicts it, so it checks that the field obeys it.*

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

---

## 10. What is built, what is hoped for, and the known holes

**Built (mechanisms):**
- the conserved energy, the source and the sink;
- upkeep, action costs and dissolution;
- a turnover hazard;
- later, a depletable source and fire;
- optionally, thermal noise in the phases.

**The declared constants:** J_in, u, the hazard, u₀, u₁, E_obs and T.

**Hoped for (processes), each with its test:**

| Process | Its test |
|---|---|
| Self-maintenance | the L2 test by intervention (O8) |
| A need, or valence | stage 4's hypotheses, tested against the store |
| Avoidance of fire | the first-repulsor test (register item 9) |
| Closure | O9 |
| Seeking input when input is food [H] | a later stage; never assumed |

**Known holes:**
- **The source rule is a design choice, and it carries knowledge.** §4.4 shows that it decides stage 1's length result.
- **Energy as a hidden single score.**
  - **The risk:** selection will favour efficient organisms, and that is selection, not the gate. The gate's profile stays per context.
  - **The guard:** no readout ranks structures by energy alone, and energy enters comparisons only as one probe among others.
- **"Thermodynamics" here is the world's declared physics.** It is not the machine's heat. The hardware's Landauer limit plays no part, and no claim about hardware entropy is made.
- **Stage 1 has no temperature,** so it has no σ, only throughput, upkeep and lifetimes (O2).
- **A NESS is not the discriminant** (§3.9). The layer makes L1 possible. It says nothing yet about L2, L3 or closure.

---

## 11. Order of work, and decisions for Milo

**Order:**
1. **The toy, TN1–TN6.** It is cheap and independent of the worlds.
2. **Stage 1N v0.2:** freeze the source rule and the turnover option, set the constants by design calculations, and register the predictions. Then the code, the checks and the scored runs.
3. **2a-N,** after 2a v0.9 has been scored on fresh seeds.
4. **2b,** with the body's store, and the welfare protocol before any fire or first repulsor.

**Decisions for Milo:**
- (a) the source rule: S2 with S3 as a control (recommended), or another;
- (b) turnover: (i) a constant hazard (recommended), (ii) or (iii);
- (c) whether imagination costs energy in 2a-N;
- (d) a set point (register item 14), or exhaustion only, or both compared;
- (e) the PH-T arm, yes or no;
- (f) whether the long Linux runs use the NESS world.

---

### 11b. Milo's decisions (2026-11-28, after the toy)

| | Decision | What it means for v0.2 |
|---|---|---|
| **(a)** | **S2 with S3 as a control** | **Stage 1N's arms:** N-A, N-B and N-C under S2, plus N-A3 under S3 |
| **(b)** | **Upkeep rises with age** (damage) | **Not** the constant hazard I had recommended. v0.2 needs a declared rule, for example u(age) = u₀ + u₁ · age per cell, with u₁ set so that old organisms tip into exhaustion. **What it changes in §4.4:** energy-limited replication is still length-neutral at a given age, but the old now die first. That is aging, not accidents, and it is a declared built-in (§10). The reaper stays as the fallback, and its share of deaths is reported |
| **(c)** | **Imagination costs energy from the start** in 2a-N | The consolidation tests are paid from the field's stores (rule in v0.2). **What it changes:** the alternating-phases prediction (notes audit §1.5) becomes part of the main arms, not a later arm. **The caveat:** energy and the price of consolidating arrive together, so 2a-N cannot separate them. That is declared now |
| **(d)** | **Compare both** in 2b: exhaustion only against a declared set point | Two arms. A set point is a target term under the D3 test, so the comparison asks whether it is needed |
| **(e)** | **PH-T as a separate arm** | Phase noise with the Einstein relation only in its own arm. The main arms keep v0.8's deterministic phases. A locked pair's σ is reported as below resolution, or by quadrature (§7c) |
| **(f)** | **The long Linux runs use the NESS world,** once stage 1N's checks pass | The welfare protocol's automatic pause (§4.2) must be in the job queue before any long run at caution level ≥ 1 |

**Next:** v0.2 for stage 1N. It freezes:
- J_in, u₀, u₁, the endowment fraction and the ancestor's starting store, set by a design-calculation script (known math only);
- the checks N-S1 to N-S5;
- the predictions H1–H5, with thresholds. H2 must be re-read under aging.

## References

Cited from memory unless marked ✓. Verify before any publication.
- Adler, R. (1946). A study of locking phenomena in oscillators. *Proc. IRE* 34: 351–357.
- Collet, P., Martínez, S. & San Martín, J. (2013). *Quasi-Stationary Distributions*. Springer.
- Esposito, M. & Van den Broeck, C. (2010). Three faces of the second law. *PRL* 104: 090601.
- Froese, T. & Ziemke, T. (2009). Enactive artificial intelligence. *Artificial Intelligence* 173: 466–500.
- Hatano, T. & Sasa, S. (2001). Steady-state thermodynamics of Langevin systems. *PRL* 86: 3463.
- Keramati, M. & Gutkin, B. (2014). Homeostatic reinforcement learning … *eLife* 3: e04811 ✓ (checked 2026-11-26, register item 14).
- Montévil, M. & Mossio, M. (2015). Biological organisation as closure of constraints. *J. Theor. Biol.* 372: 179–191.
- Ray, T. S. (1991). An approach to the synthesis of life (Tierra). *Artificial Life II*.
- Risken, H. (1989). *The Fokker–Planck Equation*, 2nd ed. Springer.
- Seifert, U. (2012). Stochastic thermodynamics, fluctuation theorems and molecular machines. *Rep. Prog. Phys.* 75: 126001.
- Still, S., Sivak, D. A., Bell, A. J. & Crooks, G. E. (2012). Thermodynamics of prediction. *PRL* 109: 120604.

**My own sources:**
- *What Does Life Do That a Star Doesn't?* (3 Oct);
- *Relative coherence and thermodynamics* (5 Oct);
- *Entre la entropía y la coherencia* (12 Sep);
- the cymatics post (9 Sep);
- *Mind-Vocabulary v2* (11 Oct);
- *Does a Graded Organizational Order Apply to Robots?* (12 Oct);
- *Does Predictive Processing Dissolve the Hard Problem?* (22 Oct);
- *What Lasts*;
- `Primitive-constraints-to-NESS-import.md` and `theseus\t1t2_results.txt` (2026-11-19).
