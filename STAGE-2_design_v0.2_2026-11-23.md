# World OS, stage 2: a concept field that perceives, remembers and finds its own self

*Design v0.2 · 2026-11-23 · written before any code. Internal note.*
- **What v0.2 adds** (03:11 UTC), at Milo's request:
  - **§9b,** how sights, words, barks, wind, ideas and metaphors become concepts;
  - **§9c,** a metaphor world;
  - **check T4 and prediction Q10.**

  Nothing from v0.1 is changed, and v0.1 is kept beside this file.
- **This version is still for discussion.** The constants in §9 are provisional.
- **Freezing it.** Before any code, v0.3 (not v0.2, as v0.1 said) will freeze the constants and re-register the predictions with exact thresholds. The predictions in §11 are dated so that their substance is on record.
- **No editing after a run.** Nothing here may be edited after a run. Corrections go in a new version.

---

## 1. Where this stage sits, and what it is for

**Stage 1** (the replicators) is a step, not the goal. It gives a mechanism by which the *laws* of a world can change between generations without anything rewriting itself.

**Stage 2** is the first step toward the goal: mechanisms by which a cognitive system can have *functional* experience of its own self.

"Functional" is used throughout in the sense of §10 of *Does Predictive Processing Dissolve the Hard Problem?*: the self is defined by what the structure does. This design says nothing about whether anything is felt, in either direction.

**What stage 2 has to show:**
1. **One law at every level.** It is weight-free, and concepts organize into families and families of families under it.
2. **Observation of an outside world** through channels, steered only by what arrives, as a child is.
3. **An always-running short-term sandbox.** It is retina-like, but with top-down feedback (*retroalimentación*).
4. **Long-term memory,** with a verifiable consolidation rule.
5. **A self that emerges, unasked.** It is the single node whose own dimension holds the entire field.

**Later, not specified here:** the emotion dimension, i.e. *Affective Contextual Topology*'s deformations acting on the hub's field (§13).

**What I am not borrowing.** No cell or DNA analogy is used literally. The sandbox borrows the *mechanisms* of the retina, not its biology.

---

## 2. The structure: nested fields, one hub

**Concepts and fields.** Everything in the system is a **concept**.
- **A node** is a concept that has a **field of its own**, whose members are the concepts it is made of. For example, an "art" node holds colours, painting and drawing.
- **The same law** (§4) governs every field, at every level. So members interact inside a node exactly as nodes interact in the main field, and families of concepts form inside nodes as they do outside.
- **The nesting ends** at elementary concepts, which have no field of their own. The maximum depth is D_max.

**Only one node holds the entire field: the hub.**
- **Ordinary nodes** hold only their members.
- **The hub** is not designated. It emerges unintentionally, as the concept of the sum of all the parts. Its own dimension holds a representation of the whole field, itself included.
- **How it can emerge with nothing designating it,** two relations are kept apart:
  - **membership:** exclusive. A concept belongs to one family, by synchrony (§6);
  - **view:** not exclusive. Every node keeps representations of the concepts it is strongly coupled to. For an ordinary node, coupling is local, so its view is its members. A node whose coupling becomes global has a view that becomes the whole field.

  "Some node's view covers the field" is therefore a measured outcome (§8), not a construction.
- **The regress is confined to the hub.** The hub's view contains the hub, whose view contains the whole field again, and so on. Only the hub faces this, because only its view contains itself.
  - **The bound:** the nesting of the hub's self-representation is capped at D_max.
  - **What is measured** is whether successive levels converge, to a fixed point, or fade. These are the outcomes of *Models of Models of Models*.

---

## 3. What a concept carries (all of it is state; there are no weights)

| Item | What it is |
|---|---|
| x_i ∈ ℝᵈ | its position in concept space |
| a_i ∈ [0, 1] | its activation |
| ā_i | its own running average of activation, at rate γ_a. Used for adaptation (§5) |
| c_i | its trace: decays at rate γ, and grows when visited. Its strength is u_i = 1/(c_i + ε), my habituation term: what is visited weakens |
| θ_i | its phase, for synchrony (§6) |
| K_i, Q_i, V_i | its *working* key, query and value (§4) |
| K̃_i, Q̃_i, Ṽ_i | its *derived* candidates, which replace the working ones only through the gate (§7) |
| parent, members, view | where it belongs, what it is made of (if a node), and what it represents. The view grows by the same rule for every node: a concept enters i's view when its coupling to i (co-activation and attention, both ways) stays above R_view for T_bind steps, and leaves when it stays below. R_view is one more provisional constant, 0.5 |

---

## 4. The law (fixed, weight-free)

**Attention within a field.** j ranges over concept i's siblings in its field, plus the concepts in i's **view** (§2). Nothing names the hub here. A node attends globally only if its view has become global, and that is the measured outcome of §8.

w_ij = softmax over j of ( β · u_j · ⟨Q_i, K_j⟩ )

**The pull.** Each concept moves toward what it attends to:

x_i ← x_i + η · Σ_j w_ij (V_j − x_i)

**The baseline is pure similarity.** With Q = K = V = x, this is parameter-free attention. Its known mathematics (Geshkovski, Letrouit, Polyanskiy and Rigollet, 2023, from memory; check before citing) is that concepts cluster, and left alone, merge.

**What keeps families apart** comes from two sources already in the design:
- **habituation,** through u_j;
- **the sandbox's centre-surround inhibition** (§5).

Repulsion is therefore not a sign assigned to some concepts. It comes out of these two terms.

**Q, K and V are derived, not learned.** Each is a rule applied to the concept's own history:
- **K̃_i, what it is:** its position x_i. For a node, the mean key of its members.
- **Q̃_i, what it seeks:** a running average, at rate γ_q, of the keys of the concepts co-active with it, across *all* channels. It is the concept's expectation of its context.
- **Ṽ_i, what it does:** its causal effect, estimated only from self-generated pulses. The system adds small random pulses to the concept's activation, and Ṽ_i is a running average of the displacement of the focus (§5) that follows them.
  - **Why only pulses:** §10's Proposition 3 says effects estimated from the system's own reactions are biased. The self absorbs part of the world.

**Attractor and repeller are measured, not assigned.**
- A concept is an *attractor* if the cognitive state, i.e. the focus (§5), tends to approach and stay near it over time.
- It is a *repeller* if the state tends to leave and avoid it.
- **The dynamics axis is kept apart from the value axis** (constructive or destructive; §8). So a *destructive attractor* can be detected rather than assumed away.

---

## 5. The short-term sandbox: always running, retina-like, with feedback from above

**The sandbox is the active context.** It runs every step, on everything active. Nothing enters long-term organization without passing through it, and then through consolidation (§7).

**Its parts** (the retinal mechanisms are from memory; check before citing):

1. **Adaptation, or gain control.** Each active concept passes on its *change* relative to its own recent average, r_i = a_i − ā_i, not its level.
2. **Two channels, ON and OFF:** (r_i)⁺ for "more than before" and (−r_i)⁺ for "less than before". These feed the value measurement (§8).
3. **Prediction, and the error.** The error is e_i = r_i − p_i, and the prediction p_i has two parts:
   - **from the side (as in the retina):** the attention-weighted response of the concept's neighbours in the sandbox. This is centre against surround, the source of lateral inhibition;
   - **from above (retroalimentación, which the retina lacks):** what long-term memory expects. The co-active concepts' queries Q, matched against long-term keys K, give an expected response for each item.

   **One switch controls the feedback from above:** it is on in arm FB+ and off in arm FB−, so its effect is measured (§10).
4. **Fovea and periphery.** A focus point f ∈ ℝᵈ, the cognitive state. Concepts within radius r_f of f are held in full detail, with their fields expanded. The rest are held only as their node's key.
5. **The focus must keep moving:**

   f ← f + η_f · Σ_i |e_i| (x_i − f) / Σ_i |e_i| + σ_s · ξ

   - **The first term** pulls the focus toward unpredicted change.
   - **The second** is the self-generated saccade, ξ ~ N(0, I).
   - **The feedback from above** also biases the pull, toward where change is *expected*.
   - **Why it must move:** a retinal image held still fades. Likewise, a sandbox with a frozen focus adapts to nothing and should go blank (check T2, §10).
   - **The saccades double as the dither** that §10 requires, to tell what the system causes from what happens to it.
6. **Compression.** What leaves the sandbox is the set of items with |e_i| > e_min. These compressed differences are the only candidates for consolidation.

**The same sandbox does two more jobs:**
- **imagination:** running the field forward with no input, to see its continuations;
- **testing changes:** running derived Q̃, K̃ and Ṽ, or a candidate family, before the gate decides.

It is the same boundary as stage 1's offspring sandbox: **everything is tried before it becomes part of the organization.**

---

## 6. Families: synchrony, and regrouping by affinity

**Phases.** θ_i advances at a rate ω_i, set by the concept's own rhythm of activation, plus a coupling term:

θ_i ← θ_i + ω_i + κ · Σ_j w_ij sin(θ_j − θ_i)

This is the Kuramoto form, with attention as the coupling.

**Binding.** A set of co-active concepts whose phase order parameter stays above R_bind for T_bind steps becomes a **candidate family**. If consolidation accepts it, it becomes a node whose field holds those members.

This works across channels: a sound, a sight and an action that lock together form one family (§9).

**Regrouping.** A member moves to another family when its attention affinity to that family's members exceeds its affinity to its own for T_move steps. The move is a change to long-term organization, so it also passes the gate.

---

## 7. Long-term memory, and the switch between the two memories

**Long-term memory is persistent organization:** the concepts, families and nodes that consolidation has accepted, plus the **anchor**, a set of past contexts against which every change is judged.

My hardware post says it: storage is not organization. No raw input is ever stored.

**Consolidation (short to long term)** uses my own verifiable test, from *Una investigación independiente sobre la organización…* (2026-08-26, §7). It asks: can part of a history be removed without changing the continuations the system can produce?
- **The continuations.** Cont_k is the sequence of foci, and the concepts they activate, over k imagined steps from the current state, run in the sandbox.
- **The test, for each candidate** (a new concept, a family, a regrouping, or new Q̃, K̃, Ṽ): compare the continuations with and without it, by the correspondence distance d.
  - **Over which contexts:** the recent contexts *and* the anchor's.
  - **If d ≤ δ_c:** the candidate adds nothing. It is redundant and simply fades.
  - **If d > δ_c:** it carries structure, and goes to the gate.
- **The gate.** Accept only if the change loses nothing on the anchor's contexts and on the recent ones (within δ), with the floors held (§9).
- **Splitting.** If the change is better in new contexts and worse in old ones (they are incomparable), keep both: the concept **splits** into two, instead of being overwritten. My lineage experiment E1 is the evidence for keeping both.
- **New or the same?** 𝒞 = e^(−d) between the old and new versions decides whether a changed concept is still the same concept (𝒞 ≥ 𝒞_id) or a new one.
- **When.** Consolidation runs every T_c steps, and whenever input is quiet. The quiet runs are a kind of offline pass; the sleep analogy is only an analogy [A].

**Retrieval (long to short term)** is attention itself. The current context's queries, matched against long-term keys, bring matching concepts back into the sandbox.

**Which memory decisions trust.** Wherever the system weights options, for example where the focus is pulled, it uses long-run frequencies mixed with recent ones, never recent alone. My *What Lasts* runs:
- recent only: 25/40 lineages survived a reversal;
- long-run: 40/40;
- half recent, half uniform: 20/20.

**Forgetting.** Long-term concepts are pruned only if removing them leaves the continuations unchanged *on the anchor's contexts and under long-run frequencies*. Otherwise pruning deletes the reserve: what rarely matters now, kept against change not yet seen.

---

## 8. What is measured, never assigned

**The value axis, constructive or destructive,** is the causal effect on continuity, measured by intervention with sham controls, as in V2b-4. Clamp or remove a concept, compare with a sham, and measure the change in:
- the persistence of the whole field;
- the hub's correspondence to itself over time, 𝒞(hub_t → hub_{t+T});
- the continuations available, my "persistence of the future".

Removing a constructive concept costs continuity; removing a destructive one helps it. The value is measured separately at each level, since it can differ between them.

**The hub.** The criteria are those of §10, with z ranging over all nodes, every epoch:
- **H1, coverage:** the share of all concepts (and channels) that z's view holds and is coupled to;
- **H3, controllability:** the influence of the system's self-generated variation (saccades, babbling, pulses) on z;
- **H7, stability:** the same z is identified across epochs.

z is **the hub** if κ ≥ 1 − δ_H, χ ≥ χ_min, and H7 holds.

**How it emerged** is then tested with §10's Proposition 4:
- **reinforcement:** links attach faster to nodes that already have many;
- **fitness:** some node is intrinsically better at coupling;
- **a head start:** the body channel, which is moved by the system's own actions from the first step.

---

## 9. The outside world (simulated first)

**Channels** (the device is never the attractor, as in *El hardware como atractor*):
- **SOUND:** S sound patterns, fixed random vectors in ℝᵈ, heard with noise;
- **SIGHT:** O objects, the same way;
- **BODY:** readings of the system's own actuators. These are the focus position, and its own voice output.

Each channel enters through a fixed transform at the boundary, with no weights. Its stream activates the nearest concept in that channel's node, or proposes a new one in the sandbox.

**Actuators** (observation and action are kept separate):
- **VOICE:** emits one of the S sound patterns, or noise. This is **babbling**. The system hears its own voice through SOUND, so its own voice is self-generated variation (the dither).
- **GAZE:** which object is in view, chosen by where the focus sits in the SIGHT node.

**The caregiver** is a scripted agent. It can never write into the field; it shapes only what arrives, and when:
- **joint attention:** with probability p_name, while an object is in view, it emits that object's "name" sound;
- **contingency:** it answers the system's voice with a sound, within a short delay, with probability p_reply;
- **noise:** it emits meaningless sounds at rate p_noise.

**The world's own events.** Objects appear and disappear as a Markov process. At a fixed time, one rarely seen object becomes common (the reversal for §7's reserve test).

**Provisional constants** (frozen in v0.2):

| | Value | | Value |
|---|---|---|---|
| d | 16 | β, η | 4, 0.05 |
| γ, γ_a, γ_q | 0.98, 0.9, 0.99 | ε | 0.1 |
| r_f, σ_s, η_f | 0.5, 0.05, 0.2 | e_min | 0.1 |
| κ, R_bind, T_bind, T_move | 0.3, 0.8, 50, 200 | D_max | 3 |
| T_c, k, δ_c, δ, 𝒞_id | 500, 20, 0.05, 0.05, 0.6 | δ_H, χ_min | 0.1, set from a null run |
| S, O | 8, 8 | p_name, p_reply, p_noise | 0.8, 0.7, 0.1 |

**The floors:**
- at least 2 families in the main field (anti-collapse);
- the hub's coverage, once a hub exists, does not fall below 1 − 2δ_H through any accepted change.

---

## 9b. How things become concepts (added in v0.2)

**Nothing is translated.** There is no dictionary from signals to symbols. A concept is a stable attractor that forms when a structure keeps recurring in what arrives *and* changes what the system can do next (it passes consolidation, §7). Every case goes through the same three steps:
1. **a fixed transform at the boundary;**
2. **the sandbox,** where adaptation and prediction pick out what is new and structured;
3. **consolidation.**

The concept's meaning is its context (its query Q), and its role is its effect (its value V). What differs between cases is what the pattern co-occurs with.

| What arrives | How it becomes a concept | What the model would show |
|---|---|---|
| **A sight** (a dog) | The focus scans it by saccades, so it arrives as patches: texture, outline, movement. Patches that keep co-occurring, and lock in phase while gaze stays on one thing, bind into a node ("dog-as-seen") whose field holds the parts | Parts → objects through the nesting, with no weights. "The same dog again" is decided by 𝒞 between two views: object permanence |
| **A word** ("perro") | The sandbox's ON/OFF changes segment the sound stream. A run of frames that keeps recurring as a unit binds into a sound-node, the word's *form*. Infants seem to segment words partly by which sounds follow which (Saffran, Aslin and Newport, 1996; from memory, check) | Its *meaning* is the cross-channel family it binds into through joint attention: the form, plus the object seen, plus what the body did. "Dog" and "perro" join the same family: two forms, one meaning |
| **A bark** | At the sound level, like a word. But it co-occurs with the dog itself (not with naming), the body reacts (startle), and it comes from something that responds | It joins the dog family directly, as a property of the dog. Sign *caused by* the thing against sign *linked by convention* emerges from context (Peirce's index and symbol, as an interpretation only) |
| **The wind** | No visible source, not controllable, does not respond: never read as an agent. Steady wind is adapted away, like a stabilized retinal image. Only changes pass the sandbox | A gust becomes a concept only if it predicts something, e.g. leaves moving. Otherwise it stays background. That is "storage is not organization", enacted |
| **An idea** (later) | No channel of its own. In imagination (the sandbox with no input), concepts already in long-term memory recombine. A combination that keeps recurring there, and changes the continuations, becomes a node whose members are concepts, not sensations | Abstraction is the same: "animal" is a node over "dog", "cat" and "bird", bound because their queries share a context profile |
| **A metaphor** (later) | Two families whose members are completely different, but whose members *relate* in a matching pattern ("time is a river": it flows, it goes one way, you cannot step back) | Correspondence under a non-trivial alignment (below) |

**A metaphor in my own mathematics.** The unified expression for correspondence is

d(A → B) = inf over g of ‖(φ_A − g\*φ_B)⁺‖,

with g the best admissible *alignment* between A and B. In stage 1, g was the identity. Here, for two families A and B:
- **φ_A** is A's inner relational structure: the matrix W_A of attention weights among its members.
- **The alignment g** ranges over the one-to-one maps from A's members to B's.
- **g\*φ_B** is W_B with its rows and columns relabelled by g.
- **The norm** is the mean over entries (p = 1).

**The definition:** *a metaphor is a small d(A → B) that is achieved only under a non-trivial alignment g*. The minimizing g is the metaphor's content: which member of one family plays the role of which in the other.

**Closest prior work** (from memory; check before citing): Gentner's structure-mapping theory (1983), in which an analogy maps relations, not attributes; Lakoff and Johnson's conceptual metaphor (1980); and Hofstadter's Copycat (1995).

**The limit.** Searching over all alignments is a hard matching problem. With families of up to 6 members it is exhaustive (6! = 720 maps); beyond that it needs a bounded search, declared when used.

## 9c. A metaphor world (added in v0.2)

Three small domains are added to the simulated world of §9. Each is presented in episodes, interleaved with the rest of the world.

- **Domain A** (in SIGHT): four new objects, a₁ … a₄, that always appear in the same cyclic order, a₁ → a₂ → a₃ → a₄ → a₁.
- **Domain B** (in SOUND): four new sounds, b₁ … b₄, with different patterns and in a different channel, but in the *same* cyclic order, b₁ → b₂ → b₃ → b₄ → b₁. A and B never occur at the same time, so nothing binds them by synchrony.
- **Domain C** (in SOUND, the control): four new sounds, c₁ … c₄, appearing in a random order.

By construction, A and B share a relational structure and nothing else, and C has no such structure. The right alignment g\* is aᵢ ↔ bᵢ, up to rotation of the cycle (4 equivalent maps out of 24).

## 10. Checks and arms

**Checks before any arm is scored:**
- **T1, the known mathematics.** With habituation and inhibition off, pure attention merges the concepts into one cluster. With them on, at least 2 families persist.
- **T2, the retina's test.** With the focus frozen (σ_s = 0, η_f = 0) and steady input, the sandbox's output, Σ|e_i| per step, falls below 10 % of its unfrozen level within 200 steps.
- **T3:** determinism with a fixed seed, as in stage 1.
- **T4, the metaphor measure on known answers** (added in v0.2). This runs on hand-made matrices, before any world run.
  - **A relabelled copy:** take a 4 × 4 weight matrix and a copy of it with rows and columns relabelled by a known map. The exhaustive search must give d = 0 at that map.
  - **A random matrix:** the same matrix against an unrelated random one of the same size must give d > 0 at every map.

**Arms** (each with 10 seeds):

| Arm | What changes | Question |
|---|---|---|
| FB+ (main) | everything on | — |
| FB− | the feedback from above off | Does top-down feedback matter? |
| SIM | Q = K = V = x, with no derivation | Do the derived Q, K and V beat plain similarity? |
| NOGATE | derived Q, K and V replace the working ones without the gate | Does the gate matter? |
| NOSPLIT | gate on, splitting off: incomparable changes are refused | Does splitting matter? |
| NOJA | p_name = 0, no joint attention | Do words need joint attention? |
| NOBABBLE | the voice is silent unless replying | Is babbling needed to separate own voice from other? |
| NOBODY | the BODY channel removed | Does the hub need the body as a head start? |

---

## 11. Predictions

### Predictions by Milo's Claude (recorded 2026-11-23 02:41 UTC, before any code)

These are mine (Claude's), with my confidence for each. The thresholds are provisional and will be re-registered in v0.2.

- **Q1, words need joint attention.**
  - **In FB+:** at least 6 of the 8 name sounds end up in the same family as their object, in at least 8/10 seeds.
  - **In NOJA:** at most 1 does, in at least 8/10 seeds.

  *Medium-high.*
- **Q2, the caregiver is read as an agent.** In FB+, the caregiver's sounds form a family in the SOUND node that the system's own voice *controls* (H3 > χ_min, because the caregiver answers), while the noise sounds do not. In at least 7/10 seeds. *Medium.*
- **Q3, babbling separates own voice from other.**
  - **In FB+:** the system's own voice and the caregiver's voice end up in different families, and the own-voice family is bound to the BODY node, in at least 7/10 seeds.
  - **In NOBABBLE:** in at most 3/10.

  *Medium.* This is Proposition 3 of §10, in this setting.
- **Q4, a hub emerges, seeded by the body.**
  - **In FB+:** a node meets H1, H3 and H7 by the end of the run in at least 6/10 seeds, and in most of those it is the BODY node or a family containing it.
  - **In NOBODY:** a hub meets H3 in at most 3/10.

  *Low-medium.* This is the prediction I am least sure of.
- **Q5, feedback from above helps.** FB+ has a lower mean sandbox error than FB−, and binds words (Q1) faster, in at least 8/10 paired seeds. *Medium.*
- **Q6, splitting protects old abilities.** After the reversal, NOSPLIT loses more correspondence to the anchor's concepts than FB+, in at least 7/10 paired seeds. *Medium-low.*
- **Q7, derived beats similarity.** FB+ binds words in fewer steps than SIM, in at least 7/10 paired seeds. *Low-medium.*
- **Q8, the gate prevents drift.** NOGATE's long-term memory drifts further from the anchor (lower 𝒞) than FB+'s, in at least 8/10 paired seeds. *Medium-high.*
- **Q9, the hub's regress converges.** Where a hub exists, its nested self-representations converge (successive levels get closer to each other) rather than diverge, within D_max = 3. *Low.* This is a guess, and the most interesting one to be wrong about.

### Added in v0.2 (recorded 2026-11-23 03:11 UTC, before any code)

- **Q10, a metaphor is found by structure alone.** In FB+, once families for domains A, B and C have formed (§9c):
  - **the alignment:** the minimizing alignment for d(A → B) is one of the 4 right maps g\*, in at least 7/10 seeds. Chance is 4/24 per seed;
  - **the control:** min over g of d(A → B) is smaller than min over g of d(A → C), in at least 8/10 seeds.

  *Medium-low.* It depends on whether the inner attention weights come to reflect the order of appearance, which the law does not guarantee.

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

### Alisha's predictions ✍️

*(blank: hers, if she joins this stage)*

---

## 12. What is built in, and the known holes

- **Built in:**
  - **The world is designed.** Names co-occur with objects by construction.
  - **Q1** tests whether synchrony and consolidation *find* that co-occurrence.
  - **Q3** follows from §10's mathematics if the mechanism works.
- **The outside ingredient** sits in three places, and is declared there:
  - φ, the definition of continuations;
  - the boundary transforms;
  - the constants.

  As my own work says, it moves, it never disappears.
- **Known holes:**
  - The simulated world is tiny. There is no real sound yet.
  - "Continuations" over k imagined steps is one choice among many.
  - The hub criteria are estimated from finite runs.
  - Splitting can multiply concepts without limit. Only consolidation's redundancy test holds it back, and that is untested.
  - With 10 seeds per arm, only large effects will show.
- **Not settled here, on purpose:**
  - whether anything is felt;
  - whether "functional experience" is experience. This design measures the functional criteria only.

---

## 13. Later stages (not specified here)

1. **Real channels** on the Linux machine: a microphone, then a camera.
2. **The emotion dimension.** *Affective Contextual Topology*'s deformations, acting on the hub's field.
   - **The deformations:** of the measure (attention), of how losses combine (p), and of what counts (φ).
   - **Valence:** the rate at which the hub's correspondence to its own setpoint is lost or regained.
3. **Laws that change between generations of worlds,** through stage 1's mechanism. It is not yet decided whether the constants may vary at all.
4. **Two open choices for Milo:**
   - stored couplings between concepts, against couplings always recomputed from the current state;
   - fixed constants, against constants that vary between worlds.

---

## 14. Records

- **Code** will live in `world-os\src\` and run scripts in `world-os\run\`, listed in `CODE-INDEX.md`, as for stage 1.
- **Order of work:**
  1. Discussion of v0.1.
  2. v0.2 freezes the constants and re-registers the thresholds.
  3. Milo's and Alisha's slots are filled in or left blank.
  4. The code is written.
  5. T1–T3 must pass.
  6. Only then the scored arms.
- **Stage 1's 30 scored runs** are still to be made. They don't block stage 2's design.
