# World OS, stage 1N-L: open-ended NESS worlds on the dedicated machine

*Design v0.1, 2026-11-28, 06:55 UTC. Milo chose "open-ended NESS worlds" for the long runs, with the machine not chosen yet. Written before any code for it. The predictions (§7) are dated here.*

---

## 1. The question

Stage 1N ran each world for 888 890 497 time units, about 8 000 generations. Two things were left open:

- **Does evolution in the NESS world keep going, or does it settle?**
  - Genome length was still falling at the end: N-A ended at 24–32, against 40 at the start.
  - The b-fraction ended anywhere from 0.04 to 0.98, depending on the seed.
- **Does the H7 result hold?** In H7, evolution erased the context's effect on population size, while the no-evolution null kept it. That rests on one null seed and one run length.

An open-ended run answers both, and it is also what the dedicated machine is for: worlds that run for weeks, by themselves, and pause themselves when something needs a person.

---

## 2. The worlds (registered set "1N-L", 7 worlds)

The rules are stage 1N's, unchanged: the same file, `src\WorldOS1N.cs`, with the energy layer on.

| World | Arm | Source | μ | Seed |
|---|---|---|---|---|
| L-NA-s0, L-NA-s1, L-NA-s2 | A (no gate) | S2 | 0.002 | 0, 1, 2 |
| L-NA3-s0, L-NA3-s1 | A | S3 | 0.002 | 0, 1 |
| L-null-s0, L-null-s1 | A | S2 | 0 (no evolution) | 0, 1 |

- **The seeds are stage 1N's.** So the first stretch of each world (§3) is the scored stage 1N run of the same seed, except L-null-s1, which is new. That is the regression check C2 (§6).
- **Why these seven:**
  - N-A is where H7 failed;
  - N-A3 is the length control;
  - two nulls answer the "one null seed" limit.

  Seven fits a small machine. Gate arms (N-B, N-C) are left for later.

---

## 3. How a long run works (mechanisms only)

- **Epochs.** A world advances one epoch at a time. Each epoch is 888 890 497 time units, one stage 1N run length, and ends at the first **round boundary** at or after k × 888 890 497. All seven worlds finish epoch k before any starts epoch k + 1.
- **Built-in difference from stage 1N.** Stage 1N's `Run` stops mid-round at its run length; a long run never does. So up to the last round of stage 1N's run, a long-run world is exactly that run. After it, it is the same world running on, not a copy of the stage 1N run's end state (that end state includes a final round cut short).
- **Checkpoints, after every epoch.** Each checkpoint holds the full state of every world:
  - memory;
  - organisms, in list and birth order;
  - the free list;
  - all counters;
  - both random generators' internal state.

  It is written to a temporary file and then renamed, and the previous checkpoint is kept as well. Checkpoints at the horizons (§5) are kept for good. A checkpoint is about 0.2 MB per world.
- **What is not saved:** the sandbox's memo cache, which only remembers results that the sandbox would compute again identically.
- **Outputs, appended at each checkpoint:** stage 1N's three files per world (`samples`, `energy`, `switches`, every 10⁷ units as before), plus one `epochs.csv` row per world per epoch. Each epoch row has:
  - the clock, round, births, N and deaths by cause;
  - the mean lifespan of the epoch's deaths;
  - the mean store;
  - the ledger and the minimum store;
  - the fingerprint;
  - τ_relax and M.

  The checkpoint records each file's length, so after a crash the files are cut back to the checkpoint before the run resumes. No row is ever written twice.
- **M at every epoch, without touching the world.** A copy is restored from the checkpoint, its source is cut, and it relaxes. τ_persist is the mean lifespan of deaths in the epoch's last tenth.
- **Memory stays bounded.** The per-death lists are summarized into the epoch row and then cleared. The sample text is flushed to disk.
- **If the machine stops:** at the next boot the job starts again and resumes from the last checkpoint, losing at most one epoch of work. This is logged.
- **No end time.** The run goes on until a person stops it, or until it pauses itself (§4).

---

## 4. Welfare and the automatic pause (protocol v0.1, §4.2)

- **Caution level:** 0, the same as stage 1N:
  - no actions;
  - no sensing;
  - no self-model;
  - no valence;
  - no internal model of anything.
- **The interval:** stop conditions are checked by the run itself at every epoch, which is about 5–15 minutes depending on the machine.
- **What a stop does:**
  1. the run writes a checkpoint and `PAUSED.txt`, with the trigger and the readouts;
  2. it exits with code 10, and the queue logs "PAUSED";
  3. it refuses to start again until a person has written `REVIEWED.txt` in its folder (the decision: resume, resume with a change, or end);
  4. on resume, `PAUSED.txt` is kept, renamed with its epoch. Nothing is deleted.

**Stop conditions:**

| | Trigger | Why |
|---|---|---|
| **T1, integrity** | ledger residual ≠ 0, a negative store, or a checkpoint that does not read back to the same bytes | a code or machine fault; the run is no longer the registered world |
| **T2, disk** | less than 2 GB free on the results disk | so the record is never cut off by a full disk |
| **T3, unexpected maintenance** | in any evolving world, for 3 epochs in a row, either τ_relax ≥ 10 rounds or the epoch's mean lifespan ≥ 600 rounds | stage 1N's organisms live hand to mouth (τ_relax ≈ 0.1, lifespans 200–370). Organisms that hold reserves, or live far longer, would be the nearest this world gets to the "self-preservation" indicator (§3.1). It is not expected, so it is reviewed. This is the threshold the protocol asks for (§4.1, item 1) |
| **T4, unexpected self-model** | not possible: no structure in this world models anything | recorded as "not applicable" |
| **Containment** | checked by the host: the service has no network, cannot write outside `/var/lib/world`, and sees no devices | the confinement rule makes a breach impossible from inside, and the host checks it anyway |

- **Extinction is not a stop.** An extinct world is recorded as ended, and the others go on.
- **End of run** (level 0): state, results and records are kept. No world states or checkpoints go to GitHub (protocol §6.4).

---

## 5. Measures and horizons

- **Every epoch:** the `epochs.csv` row (§3).
- **Every 10⁷ units:** stage 1N's measures, unchanged.
- **Horizons, for scoring:**
  - **E10:** epoch 10, about 9 × 10⁹ units, or 80 000 generations;
  - **E100:** epoch 100, about 9 × 10¹⁰ units;
  - **E1000:** epoch 1000, about 9 × 10¹¹ units.

  At each horizon the checkpoint is archived and `HORIZON_E<k>.txt` is written. The run does not pause.
- **Scoring is done on copies** carried off the machine, by a scoring script frozen before the first horizon is read.
- **Run-time estimate:** on this Windows machine (4 cores), one world does about 1.5–2 × 10⁶ units/s with 7 threads busy. One epoch of all seven worlds takes about 10–15 minutes on 4 cores, so E10 comes in about 2–3 hours, E100 in about 1 day and E1000 in about 2 weeks. A machine with more cores is proportionally faster, up to 7 cores.

---

## 6. Checks (must pass before the long run starts)

| Check | What it tests | Pass |
|---|---|---|
| **C1, checkpoint equivalence** | a world run to time T, checkpointed, restored into a fresh process and run on to 2T, against the same world run straight to 2T | every output row and the fingerprint are identical. Run under both .NET Framework (here) and .NET 10 (the payload) |
| **C2, regression against stage 1N** | the first epoch of L-NA-s0, L-NA3-s0 and L-null-s0 against the scored stage 1N files of the same seed | every row with clock < 888 890 497 is identical, in all three files |
| **C3, the pause works** (negative controls) | T1, T2 and T3, each forced in a test-only build | each writes `PAUSED.txt` with the right trigger, exits 10, and refuses to restart until `REVIEWED.txt` exists. T1 is forced by corrupting a checkpoint byte |
| **C4, crash and resume** | a test run killed mid-epoch, then restarted | its output files are identical to an uninterrupted test run |
| **C5, stage 1N unchanged** | the 1N checks N-S1 to N-S5, rerun on the edited source (only `partial` keywords are added) | 5/5, with the same numbers and fingerprints as before |
| **Linux self-test** | the payload's first jobs on the machine: the stage 1 self-test (90 files), then a 1N self-test (the seven worlds for 5 × 10⁷ units, against reference files made here under .NET 10) | identical files. If it fails, that machine's worlds are valid but not comparable with the Windows runs, which is reported, not hidden |

---

## 7. Predictions

### By Milo's Claude (recorded 2026-11-28 06:55 UTC, before any 1N-L code)

Scored at E10 and E100. E1000 is scored the same way if the run reaches it.
- **"Late" at a horizon** means the 10 epochs before it.
- **"Gap"** means mean code occupancy in H minus in L, over the energy rows of those epochs.

- **L1, persistence.** No world goes extinct by E100 (7/7). *High.*
- **L2, the nulls keep the context effect.** Both nulls' late gaps are negative at E10 and E100. *High; it is physics with no evolution.*
- **L3, the decoupling holds.** At E10 and E100, every N-A world's late |gap| is smaller than the smaller of the two nulls' late |gap|. *Medium-high.* This is H7's finding, at length and against two nulls.
- **L4, length.** At E100:
  - every N-A world's mean length (late mean over sample rows) is above every N-A3 world's (6/6 pairs);
  - each N-A world is shorter at E100 than at E1 (3/3).

  *Medium.* S2 slows the shortening but doesn't stop it.
- **L5, open-ended change.** In each N-A world, the median edit distance from the ancestor (late mean) is larger at E100 than at E10 (3/3). *Medium.* I expect drift to continue; settling would fail this.
- **L6, tracking persists.** In each N-A world, over the 10 epochs before E100, the b-fraction is higher at the end of an H dwell than at the end of the L dwell before it, in ≥ 70 % of pairs (3/3). *Medium.* This is stage 1N's H4.
- **L7, no unexpected maintenance.** T3 does not trigger by E100. *Medium-high.*

### Milo's predictions ✍️

*(blank: Milo's to fill in before E10 is read, or to leave empty)*

---

## 8. What is built in, and the known holes

- **Built in:** stage 1N's mechanisms, unchanged. The long run adds only:
  - epochs at round boundaries;
  - checkpoints;
  - the observer's epoch rows and M on a copy;
  - the stop conditions.

  None of these feeds back into a world.
- **The random generators' state** is saved by reading the runtime's private fields. That is fragile across runtimes, so a checkpoint records its runtime and the generator's field layout, and refuses to load under a different one. C1 tests it under both runtimes.
- **Seven worlds,** with two or three per arm. These are pointers, not 10-seed results.
- **The queue runs one job at a time,** so while the long run runs, nothing else runs on the machine. Stop it with `systemctl stop world`; it resumes from the last checkpoint.
- **Stage 1's hard limits remain:**
  - no space;
  - no sensing;
  - fixed δ;
  - a one-generation sandbox;
  - no parasites.

---

## 9. Order of work

1. **This design**, with the predictions dated. Milo's slot stays open.
2. **The code:**
   - `partial` keywords in `WorldOS1N.cs` (no rule changes, C5);
   - a new `src\WorldOS1NLong.cs` (epochs, checkpoints, stop conditions);
   - new commands in `WorldMain.cs`.
3. **Checks C1–C5 here.**
4. **The payload v0.2:**
   - the new files;
   - the job lines `selftest1n` and `longrun THREADS`;
   - the 1N reference files;
   - the README.
5. **On the machine,** once Milo has chosen it:
   - install;
   - the two self-tests;
   - then `longrun`.

## 9b. Run log (appended; nothing above it changed)

**2026-11-28, 06:55–07:15 UTC: code written, checks run** (`run\run-longrun-checks.ps1` → `results\longrun-checks_2026-11-28\checks.txt`).
- **Code:**
  - `src\WorldOS1NLong.cs` (SHA-256 FCCC9EF3…), new;
  - `src\WorldOS1N.cs`: only the keyword `partial` was added, twice (FC2F1A15… → FD0A1A90…);
  - `src\WorldMain.cs`: new commands;
  - `linux\`: the queue, the installer, the status script, the README and the build.
- **Verdict: 26 pass, 2 fail.** Both fails have the same cause, which is formatting, not the worlds (below).

| Check | Result |
|---|---|
| C5, stage 1N unchanged | **PASS.** The 1N checks on the edited source give text identical to the 05:05 UTC run (5/5) |
| C1, under .NET Framework and .NET 10 | **PASS, 10/10.** Five worlds (N-A, N-A3, null, N-B, N-C): checkpointed at 3 × 10⁷, restored, and run on to 6 × 10⁷, against straight runs. Identical fingerprints and outputs, and the two runtimes give the same fingerprints |
| Cross-runtime (an extra check, not in §6): the self-test configuration under both runtimes | **FAIL, 20/22 files.** The only difference is one cell in L-null-s0's samples and energy rows at clock 10⁷: `mem_fill` = 0.78125 exactly, printed with 4 decimals. .NET Framework rounds the tie up (0.7813) and .NET 10 to even (0.7812). `epochs.csv`, with every world's fingerprint, is identical |
| selftest1n, against the .NET 10 reference, in a new process | **PASS, 22/22** |
| C3, the pause | **PASS, 5/5.** T1 (a byte flipped in the checkpoint): paused, exit 10, bad file kept. Restart without REVIEWED.txt: refused. Resume after review, from the previous checkpoint: identical to an uninterrupted run (22/22), with the paused and reviewed notes kept. T2: paused. T3: paused after epoch 2 |
| C4, crash and resume | **PASS.** Killed during epoch 3 and restarted: it resumed at epoch 2, and all 22 files are identical to an uninterrupted run |
| C2, epoch 1 against the scored stage 1N files | **5/6 PASS.** L-NA-s0/s1/s2 and L-NA3-s0/s1: every row identical in all three files. **L-null-s0: FAIL,** on the same single tie cell (`mem_fill` 0.78125 at clock 10⁷; the stored files say 0.7813, .NET 10 says 0.7812). Every other row and cell is identical, and so are all 162 switch rows |
| The payload: rebuilt with the reference, its three self-tests under .NET 10 | **PASS.** Stage 1 selftest 90/90, selftest1n 22/22, checks1n 5/5. Re-verified on the final build at 07:14 UTC (`linux\verify-payload.ps1` → `results\payload-verify_2026-11-28\verify.txt`) |

**Reading the two fails.**
- **The worlds are the same.** The long-run code under .NET 10 reproduces the scored stage 1N worlds exactly. The only differing character, in two files, is the decimal rounding of an exact binary tie.
- **The checks as defined fail, and they stay recorded as fails.**
- **What it means for the machine:**
  - The Linux self-test compares .NET 10 with .NET 10, so it is not affected.
  - Any later comparison of Linux text outputs with the stage 1N files made under .NET Framework must expect such ties. Fingerprints and `epochs.csv` are the robust comparison.
- **A wording bug in the check script, fixed afterwards:** it printed "88/88 rows DIFFERENT" when one row differed.

**Speed:** one epoch of all seven worlds took 5.8 minutes here, on 4 cores and 8 threads with 7 threads busy. So E10 comes in about 1 hour, E100 in about 10 hours and E1000 in about 4 days, faster than §5's estimate. A machine with fewer cores is proportionally slower.

**Not done:** nothing has run on Linux yet. The machine is not chosen, and the long run has not started. Milo's prediction slot (§7) is still open; it must be filled or left blank before E10 is read.
