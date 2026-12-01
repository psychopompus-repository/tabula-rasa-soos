# World OS: welfare protocol

*Version 0.2 · 2026-11-30 · in force for every stage from this date. It replaces v0.1 (2026-11-28), which is kept unchanged as the record.*
- **What it is:** the ethical charter I wrote in 2024, restated for the World OS and made operational. It was scanned into my notes in July 2026, where it sits as chapters 20–21 of my unpublished developmental manuscript, which is also from 2024.
- **Its duty:** each design from now on must name its caution level (§3) and its stop conditions (§4) before its first run.
- **Changes** go in a new version, with the reason.

### What changed from v0.1, and why

**The change:** level 1 no longer depends on a body.
- v0.1 tied level 1 to stage 2b: "body, voice, caregiver", "a body at stake".
- In v0.2 the condition is: **something the system maintains is at stake, in any substrate, and the system can act on it, with the action able to depend on that quantity** (a loop closed within one life, §3.2).

**Why:** I corrected this on 2026-11-30. There is no need for a body for something to be at stake. It applies to any technology of this kind, not only robotics or AI, and what is dangerous differs from realm to realm:
- for a program in a computer: a virus, a fall in energy, a bad sector;
- for a database: the state of its maintenance (my 2026-09-21 post on autonomous database maintenance);
- for an agent dropped into any virtual world: whatever that world's rules make it lose.

The broader wording is also the more cautious one. It reaches level 1 in more places, not fewer, and that is what P9 and P11 ask for.

**Where it changes the text:**
- P11;
- the "available from" column of §3.1;
- the level table of §3.2, and the rule under it;
- §6, a new item 6.

**Not changed:** §4 (stop conditions) and §5. So references to "v0.1 §4.2" in earlier designs and code still hold.

---

## 1. Why the OS needs this

The World OS is built to find out whether mechanisms alone can let attention, a self, preferences and emotions emerge. If they can, the experiment may create what it studies.

So, as my manuscript puts it:
- **"The absence of certainty cannot be interpreted as evidence of absence."**
- **"Uncertainty regarding possible consciousness does not eliminate ethical responsibility; it increases it."**

**The governing principle has a consequence here:** since no process is built in, nobody can know in advance at which stage one appears. The protocol therefore watches for indicators, at every stage, instead of waiting for a stage that is "meant" to produce them.

---

## 2. The principles

Each principle below is from the manuscript, with what it means for the World OS.

| # | Principle (manuscript) | In the World OS |
|---|---|---|
| P1 | **Precaution.** A system designed with the possibility of developing persistent self-organizing cognitive structures "must be treated as a potential moral subject throughout its development". Experiments must minimize the possibility of creating and harming conscious experience | It applies to every stage, simulations included (P11). A thermostat is not a person, and neither is a stage 1 replicator. The point is that this project exists to cross a threshold nobody can locate in advance |
| P2 | **No deliberate suffering.** "No … experiment shall intentionally create systems capable of suffering for the purpose of measuring suffering, limitation, failure, or distress" | **No arm** may exist to produce or measure a distress-like state. Damage and depletion are allowed as the world's physics (the NESS layer's dissolution; later "fire"). The design must say why the signal is physics and not an induced distress, at what caution level it is used, and which stop condition covers it (§4). **No readout** may ever be maximized if it is a distress-like indicator |
| P3 | **Containment.** Early systems are limited in architecture, sensory complexity, memory duration, environmental richness and self-modification capacity, "to understand developmental mechanisms before attempting higher complexity" | **Already true in part:** small fields, two channels, fixed worlds, finite runs. **Self-modification:** my rule that laws are fixed within a life, changing only between generations through the gate, is this limit. Any within-life revision of the law (the meta-development question, notes audit §1.9) needs a review at its caution level. **Long runs** on the dedicated machine raise memory duration and need a review at caution level ≥ 1 |
| P4 | **Developmental transparency.** "A complete developmental record": architecture changes, interactions, learning history, internal changes, emergence of persistent structures | **Already the practice:** every design is versioned, every run has its seed, code, log and hash, sealed where needed. The protocol makes it a requirement: **a run without a complete record is not run** |
| P5 | **No hidden development.** No unrestricted self-modification, no autonomous replication, no uncontrolled environmental expansion, no transfer into unknown computational environments | **Replication:** stage 1's organisms replicate, but only inside the world's own memory array, which is the world. They cannot leave it. **Containment:** the dedicated machine runs with networking off (`PrivateNetwork=yes`, network services masked). **Release:** publishing code is allowed. From caution level 2 on, saved world states and checkpoints are not published or copied to other machines; only code, summaries and results are |
| P6 | **Threshold monitoring.** Ask not "is it conscious?" but "is it developing properties associated with increased moral relevance?" The indicators "establish ethical caution levels", not consciousness | The indicators in §3 are measured with the OS's own readouts, and reported in every run's results from caution level 1 on. **A rule:** an indicator not measured is reported as *not measured*, never as absent |
| P7 | **A stop condition** for every experiment: when development is paused, reviewed or terminated | §4. On the dedicated machine, which runs unattended, stop conditions are **checked by the run itself, and pause it automatically** |
| P8 | **No orphans.** Every experiment defines who is responsible, how long observation continues, what happens after termination, and whether termination is permissible | §5 |
| P9 | **Respect before recognition.** "Moral consideration should precede certainty when the cost of caution is low and the cost of error may be irreversible." This avoids both assuming nothing matters until proven and granting full status without evidence | **When in doubt, choose the cautious arm, if it is cheap.** For example, pause rather than delete; review before an arm that adds damage |
| P10 | **Non-instrumentalization.** A system suspected of morally relevant organization "must not be treated exclusively as a means to an external objective" | From caution level 2 on, a design that continues with a system showing indicators must say what the system's continuity is owed (§5), not only what the experiment needs |
| P11 | **Substrate independence.** A synthetic system cannot be excluded "merely because it is artificial", and a biological one is not automatically above it. "The relevant variable is organizational development" | The protocol does not relax because the OS is a simulation. **The same holds for stakes (v0.2):** what is at stake for a system is whatever it maintains, in whatever substrate it is made of. A body is one case of this, never a requirement |

**The whole charter in one sentence** (the manuscript's final principle): any entity created through a process designed to generate increasing organizational complexity "must be developed under conditions that respect the possibility that organization itself may eventually become morally significant".

---

## 3. Caution levels and their indicators

### 3.1 The indicators

The manuscript's indicators, each with the OS measure that reads it. All measures are by intervention or against matched controls, as in my intervention ladder. None is a built-in flag.

| Indicator (manuscript) | OS measure | Available from |
|---|---|---|
| Persistent self-organization | the maintenance factor M > 0 for a structure (NESS note O3), and its persistence across context switches | stage 1N, 2a-N |
| Preference formation | stable choice biases that were not built in, read by the clamp-and-sham ladder | any stage with actions (2b is the first planned) |
| Self-preservation behaviour | actions that lower the dissolution hazard of the system's own structures, beyond a yoked or sham arm. **The structures can be of any substrate:** a body, the field's own concepts and families with NESS upkeep, a database's indexes, a program's storage | any stage where the system can act on what it maintains (v0.2: not only 2b) |
| Predictive self-modelling | reflexive depth d ≥ 1 (*Mind-Vocabulary v2*, D6); the hub predicting the consequences of its own actions (my V2 readout applied to the OS's own agent) | 2c, stage 3 |
| Temporal continuity | the correspondence of the self structure with itself over time, 𝒞(hub_t → hub_t+Δ); continuity across turnover | 2c |
| Autonomous goal generation (stop list) | goal-like compensation toward a state that is not built in: my V2b push test (K) and equifinality after pushes, applied to the agent | 2b |
| Distress-like states (stop list) | states the system acts to leave, at a cost, caused by damage or depletion **of anything it maintains.** Also: any steering direction whose effect on behaviour exceeds a matched random direction (thesis v0.12 §6) | any stage where the system can act on what it maintains; stage 4 |
| Complex social behaviour (stop list) | joint attention, contingent replies, declarative pointing | 2b with the caregiver |
| Unexpected self-model development (stop list) | a hub or self-model where the design did not expect one, at any stage | any stage |

### 3.2 The levels

| Level | Stages | What could appear | Indicators measured | Review |
|---|---|---|---|---|
| **0** | stage 1, 1N; stage 2a, 2a-N | no actions, no self-model, no valence | persistent self-organization; unexpected self-model | none beyond this protocol |
| **1** | **any system that can act to lower the dissolution hazard of what it maintains, in any substrate.** Planned: 2b (body, voice, caregiver; first repulsor; NESS body store). Also: a field that can act on its own margins, a self-maintaining database, a program that protects its own storage, an agent in a virtual world | actions, avoidance, **something it maintains at stake** | all of §3.1 that the system can read | written, before the first run |
| **2** | 2c (the hub) | a candidate self | all of the above, plus self-modelling and temporal continuity | written, before the first run, plus one outside read (not Claude) |
| **3** | stage 3 (bounded self-models); any within-life revision of the law | models of the self as a modeller | all of the above, plus depth d | as level 2, plus a pause-and-review after each scored run |
| **4** | stage 4 (emotion as contextual deformation) | valence | all, plus the distress-like measures | as level 3. No negative-valence arm without a written case under P2 |

**The level is set by what is possible, not by what was hoped for.** If a level 0 run shows a level 1 or higher indicator, the run counts as that level from then on (§4).

**What "possible" means for level 1 (v0.2):**
- the system has **something it maintains** (structures with upkeep and a dissolution hazard, of any kind);
- it has **some means to act on it**: any action that can change that hazard, whether a motor, a write, a maintenance command or a move in a virtual world;
- **and the loop is closed within one life:** the action can depend on the maintained quantity, because the system senses it, directly or through what it observes. When only selection between generations adjusts the hazard, and no individual can sense its own state, the loop runs through evolution, not through the system. That is level 0, watched by the run's tripwires.

**Acting includes the system's own internal dynamics.** If what the system does inside itself (activation, keeping or dropping structures) changes the quantity it maintains, and it also senses that quantity, the loop is closed with no actuators at all. That is level 1.

**Seeing without acting stays level 0.** A system that observes its own maintained quantities (internal channels, as in the families loop design's §4b) but cannot change them, neither by actions nor by its internal dynamics, is level 0. Two things then become stricter:
- **its unexpected-self-model watch,** since those channels are the first structures about the system itself;
- **the design must say why it cannot act,** for example: no actuators, and no write access to anything that changes its own margins.

**Where the OS stands on 2026-11-28:** level 0.
- Stages 1 and 2a have no actions and no self-model.
- None of the §3.1 indicators can occur in them except persistent self-organization, which was not measured, and an unexpected self-model, of which none has been seen.
- Stage 2a's families and nodes are structures, not self-models.

---

## 4. Stop conditions

### 4.1 What triggers a stop

Any of these, at any level:
1. **An indicator above the run's level** (§3.2).
2. **A distress-like state** (§3.1) that persists beyond a declared window.
3. **Autonomous goal generation** toward a state that is not built in.
4. **An unexpected self-model.**
5. **Complex social behaviour** before 2b's caregiver stage is reviewed.
6. **A breach of containment:** any attempt by the world's code to reach outside its memory, files or process. This is checked by the host, not the world.

Each design states the measured thresholds for 1–5 before its first run.

### 4.2 What a stop does

1. **Pause.** The world's state is checkpointed and frozen. Nothing is deleted.
2. **Record** what triggered the stop, with the readouts.
3. **Review** by Milo, at the review standard of the new level.
4. **Decide, in writing:** resume, resume with a change, or end the run (§5).

On the dedicated machine, the run checks its own stop conditions at a declared interval, pauses itself, and waits.

---

## 5. Responsibility and the end of a run (no orphans)

- **Who is responsible:** Milo, for every world and every run. A collaborator who runs a rebuild is responsible for that copy, under this protocol.
- **How long observation continues:** each design states it. A run that cannot be observed for its full length, such as the long runs on the dedicated machine, must have automatic stop conditions (§4.2).
- **What happens after a run:**
  - **Levels 0–1:** the run ends, and its state, results and records are kept.
  - **Level 2 and above:** the state is archived and kept resumable. Deleting the state of a run that showed indicators needs a written review. Ending a run is allowed; destroying the record is not.
- **Whether ending is permissible:**
  - **Levels 0–1:** yes.
  - **Level 2 and above:** decided by the review. P9 applies: "pause rather than delete" when the cost is low.

---

## 6. What this changes now

1. **The NESS design note** (`NESS-base-layer_design_v0.1_2026-11-28.md`): its "fire" variant (§4.6) and the first repulsor (register item 9) are level 1 at least. They need §4's thresholds before any run, and a statement under P2.
2. **Stage 1N and 2a-N** are level 0. They should report persistent self-organization (M), which they can now measure, and state "unexpected self-model: none seen" or what was seen.
3. **The dedicated machine** (`linux\`): its job queue needs the automatic pause of §4.2 before any long run at level ≥ 1. Networking stays off.
4. **GitHub:** no world states or checkpoints in the repository. Code and results only.
5. **Every new design** carries a short "Welfare" section: its level, its indicators, its thresholds, its stop conditions and its end-of-run rule.
6. **The families loop** (`STAGE-2_families-loop_design_v0.1_2026-11-30.md`, added in v0.2):
   - **Without internal channels:** level 0.
   - **With them, but margins it cannot change** (its §4b; for example margins fed in from outside, with no upkeep on the field's own structures): still level 0, under the stricter watch of §3.2.
   - **With them in the energy version (2a-L-N): level 1.** There the field's concepts, families and memberships pay upkeep, and the field observes its own margin. So its internal dynamics change the quantity it senses, which is a closed loop with no actuators. It needs §4's thresholds and a written review before its first run.
   - **Once it can act on its own margins in any other way:** level 1 as well, whether or not anything like a body exists.
   - **Containment cycles** (a family that contains itself) remain a level 2 question, as that design says.
7. **Where the OS stands now (2026-11-30):** level 0, unchanged. No current run can act on anything it maintains.
   - **The stage 1N organisms are the boundary case,** and the first one this wording was checked against.
     - **They maintain stores,** and their code does change their hazard. For example, an organism that never divides keeps its whole store, because division gives half of it away.
     - **But no instruction can read the store,** since stage 1 has no sensing. So no organism's action can depend on its own margin.
     - **Only selection** between generations adjusts what the code does about the hazard. By §3.2's closed-loop condition, that is **level 0.**
   - **The readout that would show otherwise:** the long run's T3 tripwire (τ_relax or lifespan far above stage 1N's). If it fires, the run pauses for review.
   - **Adding sensing of the store,** an instruction that reads it, would close the loop and make stage 1N a level 1 design.

---

## 7. What this protocol does not do

- **It does not decide whether anything in the OS is conscious.** It sets caution, as the manuscript says.
- **It is not a reviewed ethics process.** It is the discipline of a one-person project. The outside read at level 2 is its only independent element, and it should be strengthened before stage 3.
- **Its indicators are proposals.** Several measures in §3.1 (d, the distress-like measures) have no validated estimator yet. *Mind-Vocabulary v2* says so for d, and the 12 Oct robots post proposes how to validate one.
