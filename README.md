<p align="center"><img src="assets/logo.png" width="120" alt="Psychopompus logo"></p>

# Tabula Rasa SOOS: a self-organizing AI OS

**Tabula Rasa SOOS** (TR SOOS, the Self-Organizing Operating System) is a self-organizing AI OS: an operating system for a mind that is grown, not trained. It starts with **no weights and no pretrained content**, only fixed laws, and everything it comes to know has to be built from what it lives through.

**The system is given only mechanisms:** rules under which processes such as attention, preference, curiosity, a self and emotions might *emerge*. None of those processes is built in. Each has a test of whether the pattern that appears deserves its name.

This repository holds the code, the designs and the results of the first stages, by Enguelberth (Milo) Jiménez Mora. The project is written up at [psychopompus.substack.com](https://psychopompus.substack.com).

## The rules the project keeps

1. **Nothing pretrained, no weights.** The laws are fixed. Everything learned is state.
2. **Nothing rewrites its own code.** In stage 1, an organism can only write its child's code.
3. **Everything is tried in a sandbox before it becomes part of the system.**
4. **Values and preferences are measured, never assigned.**
5. **Every test is designed, and its predictions dated, before any code is run.**
   - Failures are reported.
   - Runs can be sealed with SHA-256 hashes before anyone looks at them.
   - Any change to a design after a run goes into a new, dated version or amendment.

## Where things stand

| Stage | What it is | Status |
|---|---|---|
| **1** | A self-replicator world. No organism can edit its own code; a child is released only if it loses nothing its parent had, in any context the parent has lived through (a dominance gate). The gate comes in three versions: none, as physics, or as inherited code | **Done.** 30 runs, sealed, then scored. See `results/stage1/RESULTS_stage1_2026-11-26.md` |
| **2a** | A weight-free concept field: similarity coupling, a retina-like short-term sandbox with feedback from above, families by synchrony, consolidation by a continuation test, and a metaphor measure | Code written; checks run 2026-11-26 (`results/stage2a/checks.txt`). T2, T3 and T4 pass. **T1 fails: the field collapses into one cluster**, because the phase-signed coupling does not keep families apart. So the scored runs were not made. **Design v0.4** (`STAGE-2_design_v0.4_2026-11-26.md`) replaces the law: an absolute kernel, an attract-or-repel sign set by co-arrival history, and sum against max as arms. Its predictions are dated. It is coded (`src/WorldOS2a4.cs`), and its checks were run on 2026-11-26 (`results/stage2a-v04/`). **The collapse is gone:** 12–20 clusters per seed, and the sign learns partners as positive and separate objects as negative. **But the retina test T2 fails.** The feedback from above keeps predicting a fall that never comes, a flaw in v0.3's top-down prediction that the old law's saturation had hidden. So the scored runs were not made. **Design v0.5** (`STAGE-2_design_v0.5_2026-11-26.md`) changes that one term: the feedback from above now predicts the *change* in what memory expects. Its predictions are re-registered and dated. It is coded, and its checks were run on 2026-11-26 (`results/stage2a-v05/`). **T2 now passes** (6.45 %). The control check T2− (the same test without feedback from above) fails at 11.7 %, so the 40 scored runs were made on Milo's decision, with the departure logged. **2 of 6 pass.** The collapse is gone (G1), and the sign learns the world, but most pairs do not bind into nodes (G2), max does not beat sum (G3), and the feedback from above helps in only 7/10 seeds (G4). The metaphor's alignment pass turned out to be decided entirely by ties: the rings collapse, because the law has no preferred distance. **Design v0.6** (`STAGE-2_design_v0.6_2026-11-26.md`) adds that preferred distance as an exclusion term that balances attraction at about 0.45. It also fixes a code bug that nested nodes inside themselves, and a tie rule that let ties count as alignment. Its predictions are dated. It is coded, and **all 12 checks pass**. In the 40 scored runs (2026-11-26), **3 of 7 predictions pass:** no collapse; both rings keep their shape in every seed; and **the metaphor by structure alone is found.** In all 10 seeds, the single best map between the two rings is one of the 8 structure-preserving ones. Still failing: the control (a structureless domain matches almost as well, because the read-out is faint), the binding of most pairs into shared nodes, max against sum, and the benefit of feedback from above. A diagnosis after the runs (not scored; `results/stage2a-v06/diagnose-G2*.txt`) shows why pairs stay apart. The attraction's reach is short: every pair that started less than 1.5 apart came together, and almost none that started 1.6 or more apart did. Nodes also split some pairs, because the family rule ties concepts by phase alone, even ones that avoid each other. **Design v0.7** (`STAGE-2_design_v0.7_2026-11-27.md`) widens the attraction's reach to the distance at which concepts are born, leaving its preferred distance unchanged, and lets a family form only among concepts that are positively associated, as a whole group. Its predictions are dated. It is coded (`src/WorldOS2a7.cs`), and its checks were run on 2026-11-27 (`results/stage2a-v07/`): **13 of 14 pass.** The pull now reaches as computed, and the family rule works on its known answers. **The sign check T5 fails** (8/10, needing 9). Every sign is right wherever both concepts exist, but some pattern concepts are missing at the end: with few families becoming nodes, the same concepts are deleted and re-created again and again. The 40 scored runs were made on Milo's decision, with the departure logged. **5 of 9 pass.** **Pairs are now captured:** in 8 of 10 seeds at least 7 of the 8 pairs end at their preferred distance, against 1 of 10 in v0.6. The rings hold, and the metaphor's alignment is found in 9/10. **But pairs still do not bind into nodes** (0/10). The continuation test makes a node only when tying its members changes the imagined future, and a captured pair, which is already active together, changes it too little. Max against sum now passes (6/10). Still failing: the feedback from above, the control of the metaphor, and one mixed node each in 2 seeds. A diagnosis after the runs (not scored; `results/stage2a-v07/diagnose-binding.txt`) finds three barriers to binding. <br>• **The continuation test changes nothing:** tying a group of associates leaves the imagined future unchanged, so the test refuses them. <br>• **Passing associations hold families back:** a concept's positive association with another sound or object, often probably from one coincidence, blocks the rule that a family must be whole. <br>• **Frequency mismatch:** a pair whose natural frequencies differ settles at a steady phase offset, which the lock count reads as unlocked. <br>**Design v0.8** (`STAGE-2_design_v0.8_2026-11-27.md`) answers each barrier. A family becomes a node when tying its members *keeps* the imagined future: this was the direction of the test in Milo's 2026-08-26 post, and v0.3 had it backwards. Families are judged on a slower, lasting association. A lock means a steady phase difference. Its predictions are dated. It is coded, and **all 15 checks pass.** In the 40 scored runs (2026-11-27), **7 of 10 predictions pass.** <br>• **Pairs bind into nodes in every seed** (v0.7: none), and every pair is captured. <br>• **The feedback from above helps** in 8 of 10 seeds, its first pass in any version. <br>• **The concepts persist.** <br>**But a matched control shows the binding is clean in only 2 seeds:** in the others, nodes of single pairs are later tied together into nodes of nodes. Mixed nodes (G7), max against sum, and the metaphor's control still fail |
| 2b–2d | body, voice and a caregiver; the hub (a self that is never designated); derived query, key and value with a gate and splitting | Designed (`STAGE-2_design_v0.3_2026-11-26.md`); each frozen before its code |
| **NESS toy** | The non-equilibrium base layer's mathematics checked on its own: a driven store with upkeep, killed processes with known exact lifetimes (`NESS-base-layer_design_v0.1_2026-11-28.md`) | **Done.** Its checks pass against the exact values (`results/ness-toy/`) |
| **1N** | Stage 1 rebuilt on that base layer: organisms live on a flux of energy through a depletable store, in a world whose context switches between L and H, which changes which instructions are cheap | **Done.** 40 scored runs, plus a drive-only null. **6 of 7 predictions pass.** **H7 fails** (6/10): the context does not move the population. The null shows why: without evolution the context does move it (about 10 % fewer cells in H), so evolution is what erases the effect. **Post hoc (Correction 2, 2026-12-06):** the population re-tunes to each context within a dwell (tracking), which closes the gap; the residual gaps follow the residual cost (Spearman ρ = −0.915). See `results/stage1N/RESULTS_stage1N_2026-11-28.md` and `results/stage1N/tracking.txt` |
| **1N-L** | The same worlds run open-ended: epochs, full checkpoints, an automatic pause on welfare triggers, on a dedicated offline Linux machine (`NESS-longrun_design_v0.1_2026-11-28.md`) | Code and checks done (`results/longrun-checks_2026-11-28/`): 26 pass, 2 fail, both the same last-digit formatting tie between .NET Framework and .NET 10, reported as fails. The machine payload is in `linux/`. **The long run has not started** |
| **Danger toy** | Danger as a context-dependent vector, learned from interactions, with no body (`DANGER-TOY_design_v0.1_2026-11-30.md`) | **Done.** 6 of 7 pass; P7 (the horizon matters) fails at 9/10. Also released on its own as [danger-toy](https://github.com/psychopompus-repository/danger-toy) |
| 2 (families loop) | Concepts that belong to several families at once, with a context trace that each interaction updates and an attract-or-repel sign that depends on context (`STAGE-2_families-loop_design_v0.1_2026-11-30.md`) | Designed; not coded |

**Welfare.** Every design names its caution level and stop conditions before its first run, under `WELFARE-PROTOCOL_v0.2_2026-11-30.md` (in force; v0.1 kept as the record). Every current world is at caution level 0. Saved world states and checkpoints are not published here, only code, summaries and results.

## What is where

- `STAGE-0-1_design_v0.1_2026-11-22.md`: the stage 1 design, with its dated predictions and run log.
- `STAGE-2_design_v0.*.md`: the stage 2 design; v0.3 and its amendments are current.
- `NOTE_parents-that-judge-their-children_v0.1_2026-11-23.md`: the idea of the stage 1 gate, with a literature check. A correction of 2026-12-07 is appended: the Darwin Gödel Machine admits a child on validity, not on its score.
- `NESS-*.md`, `DANGER-TOY_design_*.md`, `STAGE-2_families-loop_design_*.md`, `WELFARE-PROTOCOL_*.md`: the later designs and the welfare protocol.
- `src/WorldOS.cs` (stage 1), `src/WorldOS2a*.cs` (stage 2a, one file per design version), `src/WorldOS1N.cs` and `src/WorldOS1NLong.cs` (stage 1N and its long run), `src/NessToy.cs`, `src/DangerToy.cs`, `src/WorldMain.cs` (a command line for .NET).
- `run/`: the PowerShell scripts that reproduce every result.
- `linux/`: an optional dedicated machine (Debian, no network) that runs the worlds by itself. Not required.
- `results/`: everything the runs produced, including the stage 1 seal (`results/stage1/SEAL.txt`), the scoring definitions frozen before unsealing, and both sets of predictions.

## Running it (Windows)

The code is plain C# 5 with no packages. It compiles with Windows PowerShell 5.1's `Add-Type`:

```powershell
powershell -NoProfile -File run\run-sanity.ps1          # stage 1 sanity checks S1-S3
powershell -NoProfile -File run\run-stage1.ps1          # the 30 stage 1 runs and their scoring
powershell -NoProfile -File run\run-2a-checks.ps1       # stage 2a checks T1-T4
```

All runs are deterministic for a given seed.

**One note on `src/WorldOS.cs`:** the sealed stage 1 runs were made by an earlier version of this file. On 2026-11-26, scoring code and an observer-only counter were added. It was checked that the world's behaviour is unchanged: S2's fingerprints are identical, and a rerun reproduced the sealed files byte for byte.

## Credits

- **Alisha Rigsby** registered her own predictions for stage 1 before anyone saw a result. They are in `results/stage1/ALISHA_PREDICTIONS.md`, published with her agreement.
- **Who did what.** The code, the numerical checks and the predictions recorded before each run were produced with Claude (Anthropic), an AI assistant, from Milo's formulations. The research questions, the design decisions and the interpretation are Milo's.

## License

MIT. See `LICENSE`.
