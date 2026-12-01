# World OS, stages 0–1: code that writes the next generation's code, with a coherence gate on its offspring

*Design v0.1 · 2026-11-22 · written before any code. The predictions in §8 are dated and must not be edited after any run. Corrections go in a new version.*

---

## 1. The question

Can the smallest possible self-reproducing code, carrying no information about its environment, become a lineage that improves? Two rules make it mine:
1. **No organism can write its own code.** It can only write its child's.
2. **Any improvement must pass through the parent's choice of what to pass on.** That choice is checked by my comparison procedure, and the change is measured by correspondence.

This document fixes two stages:
- **Stage 0** is the bare world: replicators, copy noise, space and time.
- **Stage 1** adds the gate on offspring, in three arms that separate what the gate does from whether selection keeps it.

Later stages are listed in §10 and not specified here.

**Sources.**
- **The gate:** *Improvement Without a Single Score* (2026-11-20) and the three-layer procedure (2026-11-19).
- **Correspondence:** 𝒞 = e^(−d), from *One Expression for Comparison and Identity*.
- **Lineage results** E1–E3 and the combined world, from my lineage notes.
- **Prior art:** Tierra (Ray 1991) and Avida (Ofria and Wilke 2004), from memory; to be checked before citing.

---

## 2. The world

**Memory.** A circular array of M = 65 536 cells. Each cell holds one instruction, one of the 24 opcodes in §3. Free cells hold no organism.

**Contexts.** The world has two contexts, L and H. They switch as a two-state Markov process on the world clock, with a mean dwell of τ = 1.25 × 10⁷ time units (about 50 generations; see §6). The world starts in L.
- **What a context changes:** the time cost of instructions (§3), and nothing else.
- **Organisms cannot sense the context.** There is no instruction that reads it.

**Time.**
- **The world clock** is the total number of time units spent by all organisms.
- **The scheduler** is round-robin, giving each organism a slice of 20 time units per round. An instruction whose cost would overrun the slice runs at the start of the organism's next slice.

**Copy noise.** Each `copy` writes the intended instruction with probability 1 − μ. Otherwise it writes an opcode drawn uniformly from the 24. μ = 0.002 per copied cell.

**Death.**
- **The reaper.** When an `alloc` request cannot be met, the oldest organisms (by birth time) are removed, together with any child buffers they hold, until a free block is found.
- **Errors.** An organism that makes 50 errors is removed. §3 says what counts as an error.

**Placement.** A new child buffer goes in the first free block of the requested size, searching forward from the end of the parent's own code, with wraparound.

**Start.** One copy of the ancestor (§4) at a random position, in context L.

---

## 3. The organism and its instructions

**An organism** has:
- **its own code:** a contiguous region of the memory, which it can read and execute but never write;
- **a CPU:** an instruction pointer IP, registers A, B and C (integers), and a child write pointer w;
- **at most one child buffer:** a region it can write but not execute;
- **its life record,** kept by the world: its birth time, its error count, and the set of contexts it has lived through, i.e. those that held during any of its slices.

**Confinement.**
- IP wraps within the organism's own code.
- `copy` reads only from its own code and writes only into its child buffer.
- Anything outside these limits fails and counts as an error.

This rules out parasites, which need to execute a neighbour's code. That is a deliberate Stage 0 choice, revisited in §10.

**Templates.** `nop0` and `nop1` are labels. An instruction that takes a template reads the run of nops that follows it (up to 8). It searches for the *complement* of that pattern (0 ↔ 1) within the organism's own code, wrapping around. The template is skipped at no cost. Nops reached by ordinary execution run as no-ops, at cost 1.

**The instructions.** There are eleven functions, each with two synonyms, a and b, plus the two nops: 24 opcodes in all.

| Function | Does | Error if |
|---|---|---|
| `findb` T | Search backward from IP for the complement of T. A ← the address of the first cell of the match | no match |
| `findf` T | Search forward, starting after T. A ← the address just after the match | no match |
| `movBA` | B ← A | |
| `sub` | C ← A − B | |
| `alloc` | Allocate a child buffer of C cells, and set w ← 0 | C outside [12, 1024], or a buffer is already held |
| `copy` | child[w] ← own[B], with copy noise; then w ← w + 1 and B ← B + 1 | B outside its own code, or w ≥ child size |
| `dec` | C ← C − 1 | |
| `ifnz` | Run the next instruction only if C ≠ 0. Otherwise skip it, with its template, at no cost | |
| `jmpb` T | IP ← the address just after the complement of T, searching backward | no match |
| `gate` | Stage 1 arm C only (§5); in the other arms a no-op | |
| `divide` | Release a fully written child as a new organism, with fresh registers and an empty life record. The parent keeps its registers | no child buffer, or w < child size. Exception: right after a failed gate, `divide` does nothing and it is not an error (§5) |

**Cost by context:**
- a-synonyms cost 1 time unit in L and 2 in H;
- b-synonyms cost 2 in L and 1 in H;
- nops cost 1 in both.

This is the whole of the environment's structure. A program's speed in each context depends only on which synonyms it uses. So variants can specialize, and two variants can be *incomparable*: each faster in one context.

---

## 4. The ancestor

It is 40 cells. It uses only a-synonyms, and carries no information about the environment: it only knows how to copy itself.

| Cells | Content | Role |
|---|---|---|
| 0–3 | nop1 nop1 nop1 nop0 | start marker |
| 4 | findb | A ← the start of its own code |
| 5–8 | nop0 nop0 nop0 nop1 | template, complement of the start marker |
| 9 | movBA | B ← start |
| 10 | findf | A ← just after the end marker |
| 11–14 | nop0 nop0 nop1 nop1 | template, complement of the end marker |
| 15 | sub | C ← length = 40 |
| 16 | alloc | child buffer of 40 cells |
| 17–20 | nop1 nop0 nop1 nop0 | loop marker |
| 21 | copy | |
| 22 | dec | |
| 23 | ifnz | |
| 24 | jmpb | back to just after the loop marker |
| 25–28 | nop0 nop1 nop0 nop1 | template, complement of the loop marker |
| 29 | gate | |
| 30 | divide | |
| 31 | jmpb | back to just after the start marker |
| 32–35 | nop0 nop0 nop0 nop1 | template, complement of the start marker |
| 36–39 | nop1 nop1 nop0 nop0 | end marker |

**The template searches,** checked by hand:
- **`findb` at 4** finds the start marker at 0–3 first. The only other copy of the pattern 1110 is in cells 35–38, and the backward search reaches 0–3 before it.
- **`jmpb` at 31** also finds 0–3 first.
- **`findf` at 10** first finds the pattern 1100 at 36–39, so A = 40 and C = 40 − 0 = 40.

The implementation must confirm this (S1).

**Time for one replication** [D, from the rules above]:
- **In the sandbox** (§5), starting at cell 0 and ending at `divide`: t_L = 174 time units, t_H = 340.
  - That is 8 nops at cost 1, and 166 a-instructions at 1 in L or 2 in H.
  - The 166: 5 in the preamble, 39 full loop passes of 4, a last pass of 3, then `gate` and `divide`.
- **In the steady cycle** of the live world, from just after `jmpb` lands at cell 4: 171 in L and 338 in H.

---

## 5. Stage 1: the gate on offspring

### The mechanism

**The child is the proposed change.** Before a child is released:
1. **The sandbox.** The world runs the child's code alone, in a private empty memory, once in each context c the *parent* has lived through.
   - **No copy noise** in the sandbox.
   - **The run** lasts until the child's first successful `divide`, capped at 20 × (child length) + 100 time units.
   - **The result:** t_child(c), or "failed" if it never divides.
2. **The parent's own times** t_parent(c) were measured the same way when the parent was born. That measurement is free, and is also used by the observer.
3. **Layer 1, read.** The profile of shortfalls is ℓ(c) = max(0, ln t_child(c) − ln t_parent(c)) for each experienced context c, or ∞ if the child failed.
4. **The gate.** The child passes if and only if d(parent → child) = max_c ℓ(c) ≤ δ, with δ = 0.05. So a child may be at most about 5 % slower than its parent, in any context the parent has lived through.
5. **The price.** The sandbox's time units are charged to the parent's own clock, and the parent waits. On a failure, the world frees the child buffer and sets C ← 0. The `divide` that follows then does nothing, and this does not count as an error.

**Correspondence.** d is the correspondence distance of the unified expression, with:
- the probes X = the parent's experienced contexts;
- φ = −ln(replication time);
- p = ∞, the worst-case collapse;
- the alignment g = identity.

𝒞(parent → child) = e^(−d), and the gate is 𝒞 ≥ e^(−δ).

**Two deliberate departures from my self-update gate.** Both are declared here, before the runs.
- **No strict improvement is required.** My gate in *Improvement Without a Single Score* also requires that a change "beat the old state by more than δ somewhere". For reproduction that would block every faithful copy. Here the gate only refuses loss.
- **No anchor, no portfolio, no forward check yet.** Each is a later stage (§10), so that its effect can be measured on its own.

**What the mechanism knows.** The genomes carry nothing about the environment. The gate uses one thing: the parent's life record of which contexts it has lived through. That is the least information the procedure needs in order to read at all. With no experienced context, there is nothing to test, and the child passes untested. In practice the parent has always lived through at least one context.

### The three arms

| Arm | Who gates | Can the gate be lost? |
|---|---|---|
| **A, no gate** | nobody (`gate` is a no-op) | — |
| **B, gate as world physics** | the world, inside every `divide` | no |
| **C, gate as inherited code** | the `gate` instruction, if the organism executes it before `divide` | yes: by mutation of cell 29, or of the code around it |

**All three arms start from the same 40-cell ancestor,** so that arm C's gate begins as part of the inherited code. In arm C, a `divide` not preceded by a passing `gate` since the last `alloc` releases the child ungated.

---

## 6. Runs

- **Arms:** A, B and C.
- **Seeds:** 10 per arm, 0–9. One random stream per run, for the context switches, copy noise, placement ties and the ancestor's position.
- **Length:** 2 × 10⁹ world time units. That is about 8000 generations at a population near 1500, from 65 536 × 0.9 / 40 ≈ 1475 organisms each replicating in about 171 of their own time units.
- **The dwell τ** = 1.25 × 10⁷ units, about 50 generations. These generation counts are estimates. The real ones are measured and reported.
- **Arms B and C get fewer generations** in the same world time. Each gated birth adds one or two sandbox runs (about 174–340 units each) to the parent's 171. So results are reported both by world time and by generation.

---

## 7. Measures

Recorded every 10⁷ world time units:
1. **The population** N and the fraction of memory filled. Extinction means N = 0.
2. **The genome length** distribution.
3. **The b-fraction:** the share of b-synonyms among a sample's functional instructions.
4. **Replication time by context.** Sandbox t_L and t_H for a random sample of 100 organisms.
5. **Non-viable births:** the share of births in the period whose child fails the sandbox in the context current at its birth. This is measured by the observer, in every arm, at no cost to the organisms.
6. **Correspondence to the ancestor:** d(ancestor → sample) = max over {L, H} of the shortfall, with the observer probing both contexts. Report 𝒞 = e^(−d).
7. **Code distance to the ancestor:** the edit distance.
8. **Physical complexity** (Adami's): for the most common length class, L − Σᵢ Hᵢ, with the per-site entropy Hᵢ measured in units of log 24.
9. **Arms B and C:** the gate's rejection rate, and the share of time spent in the sandbox.
10. **Arm C:** the share of organisms whose code still executes `gate` before `divide`, checked by tracing one sandbox replication of each sampled organism.

---

## 8. Predictions

### Sanity checks (must pass before any scored run)

- **S1.** At μ = 0, in an empty world, the ancestor produces an exact 40-cell copy of itself, in every arm.
- **S2.** The same seed gives a bit-identical run.
- **S3 [D].** The ancestor's sandbox times are t_L = 174 and t_H = 340 (§4).

### Predictions by Milo's Claude (recorded 2026-11-22 21:16 UTC, before any code)

These are mine (Claude's), not Milo's or Alisha's. Confidence is given for each.

- **P1, persistence.** In arm A, the population never goes extinct (10/10 seeds), and memory is at least 80 % full within the first 200 generations. *High.*
- **P2, tracking without a gate.** In arm A, the b-fraction tracks the context. Compare the sampled b-fraction at the end of each H dwell with the end of the L dwell just before it. It is higher in at least 70 % of the pairs, in at least 8/10 seeds. *Medium.*
- **P3, the gate filters.** The rate of non-viable births in arm B is at most half that in arm A, averaged over the run, in 10/10 paired seeds. *High, and mostly built in.* The gate removes children that fail in contexts the parent has seen, which usually include the current one.
- **P4, the gate freezes adaptation.** This is the key prediction. It comes from my lineage experiment E1, where the gate alone was frozen by incomparability.
  - **Why:** a parent that has lived through both contexts blocks almost every a → b change. Making one loop instruction a b-synonym slows the copy loop in L by about a quarter, and the limit is δ = 0.05.
  - **The prediction:** the b-fraction's swing (the mean, over pairs, of the end-of-H minus end-of-L difference) is smaller in arm B than in arm A, in at least 8/10 paired seeds. *Medium-high.*
- **P5, selection erodes the gate.** In arm C, fewer than half the sampled organisms still execute `gate` before `divide` at the end of the run, in at least 7/10 seeds. *Medium-low.*
  - **The reasoning:** gating costs the parent time. Its benefit is that a non-viable child doesn't take a slot. That benefit goes to the whole well-mixed population, not to the parent's own line.
- **P6, identity.** At the end of the run, the correspondence to the ancestor (measure 6) is higher in arm B than in arm A, in at least 8/10 paired seeds. *Medium.*
- **P7, length.** In all three arms, the mean genome length at the end lies in [30, 50], in at least 8/10 seeds. Point substitutions change length only through the templates. *Low.*

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

### Alisha's predictions ✍️

*(blank: hers, if she joins this stage)*

---

## 9. What is built in, and the known holes

- **Designed in:**
  - **The environment:** it has exactly one structure, the synonym costs. Specialization and incomparability are possible by construction.
  - **P3** follows largely from the gate's definition.
  - **P4** is a consequence of a gate that refuses any loss in any experienced context. That is what is being tested: whether it shows up in an evolving population, as it did in E1.
- **What is tested:**
  - whether a coherence gate on offspring filters bad children without freezing the lineage (P3 against P4);
  - whether selection keeps a costly gate (P5);
  - whether the gate preserves identity, measured as correspondence to the ancestor (P6).
- **Known holes, declared now:**
  - **The sandbox checks only one generation.** A child that divides quickly but makes a sterile grandchild passes the gate.
  - **No spatial structure.** This probably favours losing the gate (P5), because no benefit stays local.
  - **δ is fixed and not inherited** in arm C. Only the gate's presence evolves.
  - **No sensing,** so no information can enter except through selection and the life record.
  - **Parasites are ruled out** by the confinement rule.
  - **10 seeds per arm.** Effects near the thresholds will not be resolved.

---

## 10. Later stages (not specified here)

1. **Portfolio** (Layer 2 under incomparability). When the child is incomparable with its parent, with gains in one context and losses in another, release it in a Kelly-weighted share instead of refusing it. This is the fix that E1 supports, and the direct answer to P4 if P4 holds.
2. **Anchor.** Also test against a fixed ancestor on the ancestor's own contexts, against slow drift.
3. **Forward check:** a model of the lineage's own effect on its environment, from E2. It needs an environment the lineage can change.
4. **Inherited δ and inherited editing operators.** The parent writes variations, not only noise.
5. **Sensing.** One instruction that reads the context: the Darwinian case against inheritance of what a parent experienced.
6. **Spatial structure and shared reading,** which brings in parasites, kin and local benefit.
7. **The Lego substrate:** a spatial, block-based replicator to compare with this one.

---

## 10b. Run log (appended; nothing above it changed)

- **2026-11-22, 21:27 UTC.** Code written: `world-os\src\WorldOS.cs`. Sanity checks: S1 (all three arms), S2 (arms B and C) and S3 (t_L = 174, t_H = 340) all pass. Speed: about 1–2 × 10⁷ world time units per second per run.
- **21:29–21:31 UTC. A plumbing test, not scored.** All 30 cells were run at 2 × 10⁷ units (1 % of the planned length), only to test the run and scoring code. Its output is kept in `world-os\results\plumbing-test_2026-11-22\`.
  - **What it showed early:** genome length falls from 40 to about 24–40, and arm C's gate is mostly lost within about 90 generations.
  - **The predictions** in §8 were dated before this test, and are unchanged.
- **2026-11-23: the 30 scored runs were made SEALED,** with `run-stage1.ps1 -Sealed` (2 × 10⁹ units each, 7 threads).
  - **Why sealed:** the email to Alisha (sent 04:44 UTC) offered to hold the runs so that she can write her predictions first. Milo chose to run them sealed.
  - **What "sealed" means:** nothing was scored, printed or opened. `results\stage1\SEAL.txt` holds the SHA-256 of each of the 91 output files, and a combined seal: **631ad2583a9958bc7583512e7d4a21fa730e169df383833cd05dd2139a5917a6**.
  - **Scoring** (`run-stage1.ps1 -ScoreOnly`) first checks the files against the seal, and refuses if any changed. It happens only after Alisha answers or declines.
  - **Note:** this entry was appended after the copy of this design sent to Alisha (sha256 f0336bfa…). Nothing above this entry changed.
- **2026-11-24: Alisha's predictions received,** as `ALISHA_PREDICTIONS.md`, attached to her email received at **03:31:33 UTC**.
  - **The file:** sha256 e17b69c9b0205fc41e586cd5a185e1d5b3320028fa980eaa63c0c279fa2c45a5, which matches her email. It is filed unmodified in the vault, at `raw/2026-11-24_alisha-predictions-life-world/`.
  - **Her timestamps:** her predictions run from 2026-11-23 23:42 UTC to 2026-11-24 03:23 UTC.
  - **The timing, honestly:** the scored runs had already been made and sealed, at 2026-11-23 05:21 UTC. Her predictions therefore came *after the runs* but *before anyone saw a result*.
  - **The seal check:** re-verified at 2026-11-24, about 05:25 UTC. All 91 files are unchanged, and no verdicts file exists.
  - **Her own disclosures** are recorded in her file: she had seen the plumbing-test note, and her Claude briefly saw lines of §8 and §10b without passing them on.
- **2026-11-26, 02:05 UTC: definitions frozen, before unsealing.**
  - **The decision:** Milo chose to proceed without waiting for Alisha's reply; her email's default date was 2026-11-29.
  - **What was fixed** before anything was opened:
    - `results\stage1\SCORING-DEFINITIONS_2026-11-26.md` (sha256 f5629182…c3c5e);
    - the scoring and rerun code, `src\WorldOS.cs` (sha256 6fbbd150…b6960), with `ScoreAlisha` and `RerunArmALogged` added;
    - `run\run-stage1-unseal.ps1` (sha256 e245a362…5fdb8).
  - **The counter checks out.** The observer counter for Q7 leaves the dynamics unchanged: S1–S3 pass, and S2's fingerprints are identical to those of 2026-11-22 (92B17F0A…, 615CC294…).
- **2026-11-26, 02:05 UTC: unsealed and scored.** The seal was verified, and the Q7 rerun reproduced all 20 sealed files byte for byte.
  - **Milo's Claude:** P1–P6 pass (P4 and P6 only just, at 8/10); P7 fails in all three arms (lengths end around 20–25).
  - **Alisha:** 4 of 10 checks pass, plus Q7.
  - **Details and caveats** are in `results\stage1\RESULTS_stage1_2026-11-26.md`.

## 11. Code and records

- **The code will live in** `world-os\src\`, as a .NET console app that runs on Windows and on the planned Linux machine.
- **Run commands** go in `world-os\run\`, and every file is listed in `CODE-INDEX.md`, per my rule that all code is saved in the project.
- **Outputs** go in `world-os\results\stage1\`, one CSV per arm and seed, plus a scored verdicts file.
- **Order of work:**
  1. Milo's and Alisha's prediction slots are filled in or left blank.
  2. The code is written.
  3. S1–S3 must pass.
  4. Only then the scored runs.
