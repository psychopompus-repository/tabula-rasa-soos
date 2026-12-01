# World OS, stage 2: the families loop, design v0.1 (a sketch)

*2026-11-30, 02:05 UTC. Milo's idea, written up by Claude at his request ("Yes, write it up").*

**What this is:** a sketch, with the mechanism, its forms and the tests. No constants are frozen and no predictions are registered. Those come in v0.2, from design calculations, before any code.

**What is not changed:** every stage 2a design, v0.3 to v0.8. They stay the record.

---

*Revised the same day, about 02:40 UTC: §4b (danger without a body, derived from interactions) and decisions (g) and (h), after Milo's correction. Nothing had been registered or run.*

## 1. The idea, in my words

A concept should be able to belong to several families at once, and still be **one** concept, not copies of it. Two concepts should be able to attract in one situation and repel in another.

Fire and water show both:
- they belong together, as elements;
- water puts fire out and fire boils water away, so in that situation they oppose each other;
- for the self, fire is a danger, and in some situations water is too (my pareidolia post on danger, 2026-09-27).

**The mechanism I want is a loop:**
- each concept holds the few families it is part of;
- each family holds its members;
- a **context**, set going by every interaction and situation, decides which families are awake.

Concepts, families and context feed each other in both directions.

---

## 2. What it replaces

In stage 2a (v0.3 §3–§4, v0.4 §1):
- **Each concept has exactly one parent** (the root, or a node).
- **The members of a node interact only with each other,** as siblings.
- **There is one association score Sᵢⱼ per pair,** the pointwise mutual information of arrival traces. Through cᵢⱼ = kᵢⱼ · tanh(Sᵢⱼ), it gives every pair a single sign, everywhere.
- **Phase coupling uses only the positive contributions,** so opposition can never be a lock.
- **v0.3 §4 left out "splitting, regrouping and pruning"** for a later stage.

This design is the regrouping part of that, plus two things 2a never had: a sign that depends on the context, and opposition inside a family.

---

## 3. The mechanism (forms; constants in v0.2)

### 3.1 Memberships: up-links as well as down-links

- **Each concept i has a set of memberships** {(F, mᵢF)}, where F is a family node and mᵢF ∈ (0, 1] is the strength of the membership. Each family keeps the list of its members. So every link is stored at both ends.
- **One state per concept.** Activation, position, phase and traces are held once. Every family that contains i reads and moves the same state. That is what makes it one concept in two families.
- **Who interacts with whom:** i and j interact if they **share at least one family**, or both are at the root. This generalizes 2a's siblings.
- **No containment cycles in v0.1.** A family may not contain itself, directly or through other families. See §6 and decision (e).

### 3.2 How memberships are made, kept and lost

- **Made, the first time:** by 2a's family rule, unchanged: locked pairs (|Zᵢⱼ| ≥ 0.9) with lasting association, closed and tested (v0.8 §1–§3). This gives first memberships.
- **Joined later:** a concept i that already has a family can join a further family F when two conditions hold, while F is active:
  - i locks with F's members, at any steady phase difference (v0.8 §3);
  - i's association with them, **measured only while F is active** (§3.4), is strong in absolute value.

  Then F must still pass the continuation test with i inside it (max over contexts of d ≤ δ_c, v0.8 §1). That is the same rule as for any family: a tie is allowed when it loses nothing.
- **Kept by use:**
  - mᵢF grows when i and F are active together;
  - it decays when they are not;
  - below a floor, the membership is removed. Removal only: the concept is never deleted for this, and the family is not either, if it still has members.
- **"A few" families per concept is not a fixed number.** It is whatever use sustains against the decay.
  - **In the energy world (2a-N),** each membership also costs upkeep, like a cell in stage 1N. The memberships that last are then structures the energy layer pays for, and M (the maintenance factor) can be read for them.

### 3.3 The context

- **The context trace** is a slowly drifting record of everything that has been active:

  C ← ρ C + (1 − ρ) a, over all concepts and nodes, with ρ close to 1.

  It is the Temporal Context Model's form (Howard & Kahana, 2002). Every interaction moves it a little, and every situation leaves its mark. It needs no labels, and it exists before any family does, so a new situation still has a context.
- **Each family keeps its context profile:** the running average of C over the steps when the family is active.
- **A family's activation** has two parts:
  - **from below:** its members' activations, weighted by membership. This is 2a's mean, generalized;
  - **from the context:** how well the current C matches its profile.

  So the context wakes the families that belong to situations like this one.

### 3.4 The sign comes from the families that are awake

- **For each family F, and each pair i, j inside it, a conditional association S^F_ij.** It is 2a's statistic (bias-corrected arrival traces, PMI, bounded, shrunk by evidence), computed only over the steps when F is active, each step weighted by F's activation. So S^F says how these two behave **in F's kind of situation.**
- **The pull of j on i now:**

  cᵢⱼ(t) = kᵢⱼ · tanh( Σ_F πF(t) S^F_ij + π₀(t) Sᵢⱼ )

  - **The sum** runs over the families shared by i and j.
  - **πF(t)** is F's share of the current activity among those families, plus a share π₀ for "none of them", which falls back on the overall S.
  - **With no shared family awake,** the pull is exactly 2a's.
  - **With "elements" awake,** fire and water attract. **With "the fire being put out" awake,** they repel.
  - **The magnitude** is still set by the absolute kernel kᵢⱼ. So strangers and far-apart concepts still feel almost nothing: the anti-pareidolia property of v0.4 is kept.
- **No per-context table is built in.** The contexts are the families, and the families come from the field's history.
- **Sparse data:** S^F shrinks toward the overall S by evidence (2a's m/(m + 100) form). A family seen rarely therefore changes little.

### 3.5 Opposition inside a family: phase

- **Phase coupling uses |cᵢⱼ|,** with a target offset of 0 for a positive pull and π for a negative one:

  θᵢ ← θᵢ + ωᵢ + K Σⱼ |cᵢⱼ| aⱼ sin(θⱼ − θᵢ + φᵢⱼ), with φᵢⱼ = 0 if cᵢⱼ > 0 and π if cᵢⱼ < 0.
- **Opposed members lock in anti-phase.** Each is up when the other is down, and v0.8's lock (|Z| ≥ 0.9, any steady difference) counts that as a lock. So "belonging together" and "attracting" are separate: fire and water can be one family with a steady π between them. In oscillator models with mixed-sign coupling this is a known state (Hong & Strogatz, 2011: "conformists and contrarians").

### 3.6 Top-down and the brake

- **Top-down prime:** an active family adds to its members' input. That is the "down" half of the loop.
- **When a concept is in several active families,** their primes are combined in one of two ways, and **this becomes two arms, as in my pareidolia post:**
  - **SUM:** the primes add up, so faint families can pile up;
  - **MAX:** only the strongest family primes.
- **The brake, against the 2a collapse,** where everything ends in one cluster:
  - activation stays bounded and fades (2a's 0.8 decay);
  - a family primes only when its activation is clearly above the noise floor (the σ\* idea applied to families: a faint match feels almost nothing);
  - families that share members compete for them: SUM or MAX above.

---

## 4. Mechanisms and processes, kept apart (the governing principle)

- **Built (mechanisms):**
  - up- and down-links;
  - membership strength, decay and (in 2a-N) upkeep;
  - the context trace and the family profiles;
  - the conditional association S^F;
  - the mixed pull;
  - signed phase coupling;
  - the top-down prime, with SUM or MAX.
- **Hoped for (processes), each with its test in §5:**
  - one concept with different roles in different families (multiple meaning);
  - opposition inside a category;
  - meaning that shifts with the situation.

  **None is claimed from the mechanism alone.**
- **Danger is in this design:** §4b, added the same day after Milo's correction. The first version said danger needed a body and belonged to 2b. That was wrong.
- **Not in this design:**
  - **directed relations** ("water puts out fire" is not the same as "fire boils water away"): a symmetric sign cannot say who does what to whom. That is stage 3 (role binding).

---

## 4b. Danger, derived from interactions, in any substrate (added 2026-11-30, about 02:40 UTC)

**The correction (Milo):** "no need for a body for something to be at stake". It should apply to any technology of the kind, not only robotics or AI. Danger differs from realm to realm, so it must also be derived from interactions.

What is dangerous:
- to a system inside a computer: a virus, a fall in energy, a bad sector on the drive;
- to a database;
- to an autonomous being dropped into any virtual world.

My database post (2026-09-21, on state sufficiency in autonomous database maintenance) already showed the two facts this part rests on:
- **A scalar is not enough, and the context decides.** Two maintenance states with the same mean, sum and maximum swap places as the worse one between the day and night workloads. So "how endangered am I" is not one number, and which direction matters depends on the situation.
- **Predicting harm is not choosing what to do** (its §4.6). The statistic that predicts the damage is not sufficient to pick the repair. So danger, the prediction, and response, the action, are separate mechanisms.

That post also left one question open: there, the consequence to preserve was set by the operator. This section is a way for the system to get it from its own persistence instead.

### What is at stake: whatever the system maintains

- **Every system of this kind maintains something,** and the NESS layer makes it measurable in any substrate. Its structures have upkeep and a dissolution rule, so each has a **margin** (store against upkeep) and a **dissolution hazard**. That is the stake. It is the same quantity whether the structure is:
  - a cell in stage 1N;
  - a concept, family or membership in 2a-N (§3.2);
  - an index in a database;
  - a file on a disk;
  - an agent's body in a simulation.
- **Each realm gives its own channels:**
  - a computer: energy, read errors, corrupted state;
  - a database: latency under the current workload, bloat, integrity;
  - a virtual world: whatever its rules make an agent lose.

  The mechanism does not know which realm it is in.

### How danger is derived: the system's own maintenance becomes something it observes

- **Internal channels.** The system's maintained quantities are fed to the field as observations, like sounds and objects. A falling margin, a rising hazard and a dissolution in progress are arrivals on those channels, and they become concepts by 2a's ordinary recognition. This is interoception, without a body.
- **Danger is then association, and nothing new is needed.** A concept X is dangerous **in a family F's kind of situation** when, while F is awake, X's arrivals are followed by arrivals of decline on an internal channel more often than chance. That is the conditional association of §3.4, with a lag added (X now, decline within a horizon h), computed the same way and shrunk by evidence.
  - It is **a vector over the internal channels,** not a scalar, as the database post requires.
  - It is **context-dependent** through the families. Water can be dangerous in one family's situations and sustaining in another's, because the association is computed separately in each.
  - It is **learned in each realm** from that realm's interactions. No list of dangers is built in.
- **Generalizing danger** to things that resemble X goes through the absolute kernel. My pareidolia post sets how far it should reach (σ\* linear in the distance), and asks whether faint resemblances should add up or only the strongest should count. SUM and MAX (§3.6) carry over.
- **Prediction only, as far as the design goes.** In 2a-L there are no actions, so danger here is a learned map of what predicts the system's own decline. But in the energy version (2a-L-N) the field's own structures pay upkeep. Its internal dynamics can then change the margin it observes, which is a loop closed with no actuators. **That variant is level 1** (protocol v0.2 §3.2 and §6.6).

### What changes with this, and what it means for welfare

- **"A body" in the welfare protocol now reads "anything the system maintains"** (decision (g), adopted by Milo 2026-11-30; protocol v0.2). Level 1 is reached by a system that **can act** to lower the dissolution hazard of its own structures, whatever they are made of, with the action able to depend on that quantity:
  - a database that can vacuum and reindex itself;
  - a program that moves its data off a failing sector;
  - an agent in a simulation;
  - a field whose own dynamics change the margin it observes.
- **Internal channels are self-relevant structure.** A concept meaning "my margin is falling", and associations from the world to it, are the first structures in the OS that are *about the system itself*. They are not a self-model; there is no model of the system as a whole. But they are the nearest thing so far. So in 2a-L with internal channels:
  - **unexpected self-model** (§6) is watched more closely. A family whose members span all the internal channels together, acting as one "me", pauses the run for review;
  - **distress-like states** stay impossible while the margins cannot be changed by anything the field does. In 2a-L-N they can be, so that variant needs the protocol's §4 thresholds and a written review first.

### The test, added to §5

- **A cost object z** is added to the 2a-N test world:
  - in scene type P, z's arrival is followed by a fall in the field's energy influx;
  - in scene type Q it is followed by a rise.
- **The test:**

| Test | What it shows | Passes if (thresholds in v0.2) |
|---|---|---|
| **L-T7, danger is derived and contextual** | danger without a body, learned from interactions | z's association with the "margin falling" concept is positive while P's family is awake and negative while Q's is. It is about zero in LOOP-SHAM, and of one sign only in TREE. Concepts never followed by decline have about zero danger |
| **L-T8, danger generalizes as far as the kernel allows** | the pareidolia rule for danger | a concept near z in the field gets danger in proportion to the kernel. A concept far from it (d > σ\*) gets almost none. SUM and MAX are reported |

---

## 5. The test world and the tests (thresholds in v0.2)

**Two structures are added to 2a's world,** so the truth is known by construction:
- **A shared concept h:** it arrives with ring A in one scene type and with partner pair 2 in another. It should end in **both** families.
- **A two-faced pair u, v:**
  - in scene type P they arrive together;
  - in scene type Q they alternate: u's arrivals end when v's begin, and v's end when u's begin.

  They should attract in P and repel in Q.

**The arms:**
- **LOOP-SUM** and **LOOP-MAX:** the full design;
- **TREE:** 2a v0.9 as it is, one parent and one sign. It is the baseline;
- **LOOP-SHAM:** the pull uses family activities taken from a random other time. The structure is the same, but the context is wrong.

**The tests:**

| Test | What it shows | Passes if (thresholds in v0.2) |
|---|---|---|
| **L-T1, the same concept** (identity) | a concept in two families is one concept | clamping h's phase or position while only family A is awake changes h's behaviour later inside family B, more than a sham clamp does. In TREE, h has only one family, so nothing can carry over |
| **L-T2, the sign flips with the situation** | context-dependent attraction | c_uv > 0 in P scenes and < 0 in Q scenes, in LOOP. In LOOP-SHAM no reliable flip. In TREE one sign only |
| **L-T3, opposition as a lock** | belonging without attracting | u and v end in one family, locked near π apart in Q scenes and near 0 in P scenes |
| **L-T4, no runaway** | the brake works | the number of families awake at once stays bounded, and 2a's no-collapse check (T1b) still passes |
| **L-T5, nothing else broken** | regression | every v0.9 check still passes in LOOP. Every 2a structure (pairs, rings A and B, clique C) is still found |
| **L-T6, memberships are kept by use** | no fixed number | memberships per concept are reported; unused ones fade; with no shared scenes, h ends with one family |

**SUM against MAX** is reported on L-T2 and L-T4. The question my pareidolia post left open, sum or max, gets a third setting here.

---

## 6. Welfare (protocol v0.2)

- **Caution level: 0 for 2a-L** (no internal channels): there are no actions and no valence, as in 2a. Multiple membership and context are structures, not a self-model. **2a-L-N with internal channels is level 1** (§4b; protocol v0.2 §6.6).
- **Containment cycles are forbidden at level 0.** A family that contains itself, or a loop of families containing each other, is self-reference, and that is the kind of structure from which a self-model could grow. Allowing it would make this a level 2 design at least (a candidate self), with a written review and an outside read first (protocol §3.2). This is decision (e).
- **Indicators:**
  - persistent self-organization: M, for the memberships in 2a-N;
  - unexpected self-model: watched as a **stop condition.** Any family whose members come to include a node that stands for the whole field, or for the family itself, pauses the run for review.
- **Stop conditions:** as above, plus the run's own T4 (runaway).
- **End of run:** level 0, so state, results and records are kept.

---

## 7. Precedents (it is not invented from nothing)

- **Interactive activation** (McClelland & Rumelhart, 1981): letters and words feed each other, bottom-up and top-down.
- **Adaptive Resonance Theory** (Grossberg; Carpenter & Grossberg, 1987): categories with top-down expectations, and a match criterion (vigilance) before a category resonates. That is §3.6's floor.
- **Copycat's Slipnet** (Hofstadter & Mitchell, 1994): the closest one. Links are labelled by concepts, and when a label concept is active its links shorten, so related concepts come closer. Context changes distance; this design also lets it change sign.
- **The Temporal Context Model** (Howard & Kahana, 2002): the drifting context of §3.3.
- **Link communities** (Ahn, Bagrow & Lehmann, 2010): overlapping families, found by grouping links rather than nodes.
- **Mixed-sign oscillators** (Hong & Strogatz, 2011): anti-phase groups, §3.5.

---

## 8. Built in, and the holes

- **Built in:**
  - the forms of §3 (the context trace's form, the mixed pull, the signed phase target, the prime rules);
  - their constants, which v0.2 sets from design calculations on this world's own schedule. That is a concession, as in v0.8.
- **Holes known now:**
  - **S^F needs more data** than S. It is shrunk toward S, so families seen rarely say little.
  - **A family's activation and its members' activations feed each other,** so the brake (§3.6) has to be checked against the known mathematics before any scored run, as T1 was in 2a.
  - **2a's families must be reliable first.** v0.8's G7 failed: mixed nodes, one level up. Overlap on top of mixing would be unreadable. So this design waits for 2a v0.9 (λ = 0.01 or threshold 1.0, on fresh seeds).
  - **"The context" is a trace of activity,** not the world's scene labels. If L-T2 fails, one cause may be that the trace does not separate P from Q. A diagnostic arm with the true scene label (physics, not mind) can tell the two failures apart. It is reported, not scored.

---

## 9. Decisions for Milo

| | Question | My recommendation |
|---|---|---|
| **(a)** | Where it runs: as **2a-L** (an extension of 2a, after v0.9), or in a later stage (2d, where v0.3 put regrouping) | **2a-L.** It needs no actions, and it is the regrouping 2a lacks |
| **(b)** | The context: the drifting trace only, the active families only, or both | **Both:** the trace starts it and wakes the families, and the families set the sign |
| **(c)** | Several families priming one concept: SUM, MAX, or both as arms | **Both as arms.** It is the question your pareidolia post left open |
| **(d)** | What keeps memberships: decay alone (2a), or upkeep too (2a-N) | **Decay in 2a-L, upkeep in 2a-N.** Then M can be read for memberships |
| **(e)** | Containment cycles: forbidden at level 0, or allowed with the review of level 2 | **Forbidden for now.** Allowing them is a step toward self-reference, and deserves its own design |
| **(f)** | The test world: add h (the shared concept) and u, v (the two-faced pair) to 2a's world | **Yes.** Without known answers, L-T1 to L-T3 cannot be scored |
| **(g)** (added with §4b) | The welfare protocol's wording for level 1: "a body at stake" becomes "anything the system maintains, in any substrate, with the means to act on it" | **Decided: yes** (Milo, 2026-11-30). Done as protocol v0.2, which adds that the loop must be closed within one life, and that internal dynamics count as acting |
| **(h)** (added with §4b) | Internal channels (the system's own margins, as observations) in 2a-L-N, with the cost object z | **Yes,** once 2a-N exists, as a **level 1** design (protocol v0.2 §6.6): thresholds and a written review before its first run. Danger then comes from the existing machinery, with no danger rule of its own |

**Order of work, once decided:**
1. v0.2: constants from design calculations, thresholds, and predictions dated before code;
2. the code;
3. the checks;
4. the scored arms on fresh seeds.
