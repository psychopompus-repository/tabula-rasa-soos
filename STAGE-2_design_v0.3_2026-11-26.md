# World OS, stage 2: a concept field that perceives, remembers and finds its own self

*Design v0.3 · 2026-11-26, 02:31 UTC · written before any stage 2 code. Internal note.*
- **What v0.3 does.** It splits stage 2 into four sub-stages, and **freezes stage 2a completely**: its algorithm, constants, measures, checks and predictions. The other sub-stages keep their v0.2 text, which is still for discussion, and each is frozen in its own version before its code.
- **Earlier versions,** v0.1 and v0.2, are kept unchanged beside this file. Everything in v0.2 not mentioned here stands, as the design of 2b–2d.
- **No editing after a run.** Nothing here may be edited after a run. Corrections go in a new version.
- **Disclosure.** These predictions were written after I had seen stage 1's results (unsealed 2026-11-26, 02:05 UTC). Stage 1 is a different world, but §1 says which of its lessons are built in here.

---

## 0. The four sub-stages

| Sub-stage | What it adds | Tests from v0.2 | Status |
|---|---|---|---|
| **2a** | the weight-free field law, the retina-like sandbox with feedback from above, families by synchrony, consolidation by my continuation test, and the metaphor measure. Only two sensory channels; no caregiver, no actuators except the moving focus | T1–T4, Q10 (re-registered), and new F1–F4 | **frozen here** |
| 2b | the BODY channel, the VOICE and GAZE actuators, the caregiver, words and agents | Q1, Q2, Q3, Q5 | v0.2 text, to be frozen before its code |
| 2c | views, the hub, and the hub's regress | Q4, Q9 | the same |
| 2d | derived Q, K and V, the gate on changes, splitting, the reversal, and the reserve | Q6, Q7, Q8 | the same |

---

## 1. Three lessons from stage 1, and where they enter

1. **A gate that refuses only loss** lets through every change that is better everywhere, and damps only trade-offs. In stage 1, genomes shortened by about 70 % right through the gate.
   - **Where it enters:** in 2d, splitting, which keeps incomparable changes instead of refusing them, is the mechanism the gate needs. The NOSPLIT arm stays.
2. **One-way correspondence is not resemblance.** d(A → B) counts only what B *lost* of A, so a B that is better everywhere scores 𝒞 = 1 however different it is.
   - **Where it enters:** **identity** ("is a changed concept still the same concept?", v0.2 §7) uses the two-way distance, d_id = max(d(old → new), d(new → old)). One-way d is used only where loss is the question.
3. **Know what a measure can see.** Stage 1's P7 failed on an intuition about genome length, and §3.6 below found a blind spot before any run. Attention weights here are symmetric, so a cycle's *direction* is invisible to them. Q10 is re-registered accordingly.

---

## 2. Stage 2a: the world

**Time** runs in discrete steps. One run is 50 000 steps.

**The patterns:**
- **The regular world:** 8 object patterns o₁ … o₈ and 8 sound patterns s₁ … s₈. Each is a random vector in ℝ¹⁶, normalized to length 1.
- **The metaphor domains of v0.2 §9c:** 4 objects a₁ … a₄ (domain A), 4 sounds b₁ … b₄ (domain B), and 4 sounds c₁ … c₄ (domain C).

**Scenes.** The world runs in scenes of 50 steps, drawn independently, each with these probabilities:

| Scene | Probability | What arrives |
|---|---|---|
| **regular** | 0.6 | One object oₖ (k uniform) is present all 50 steps. With probability p_pair = 0.8, its partner sound sₖ is also present all 50 steps. Otherwise, a sound drawn uniformly from the 8 is present. This is the "bark" kind of co-occurrence, with no caregiver |
| **domain A** | 0.1 | a₁, a₂, a₃, a₄, a₁ for 10 steps each, starting at a uniformly random point of the cycle. No sound |
| **domain B** | 0.1 | b₁ … b₄ the same way, in the same cyclic order. No object |
| **domain C** | 0.1 | five sounds of 10 steps each, each drawn uniformly from c₁ … c₄. No object |
| **quiet** | 0.1 | nothing arrives |

**Observation.** Each step, each present pattern arrives as the pattern plus noise, N(0, 0.05² I). The boundary transform is the identity, so there are no weights.

---

## 3. Stage 2a: what each concept carries, and the step

**Each concept i carries:**
- its **channel** (SIGHT, SOUND or NODE);
- its **sensory key** pᵢ ∈ ℝ¹⁶, used only for recognition;
- its **field position** xᵢ ∈ ℝ¹⁶, which moves under the law;
- its **activation** aᵢ ∈ [0, 1], its **baseline** āᵢ, its **trace** cᵢ, its **phase** θᵢ and its **natural frequency** ωᵢ;
- its **parent** (the root, or a node) and, for a node, its **members**;
- its **status:** candidate (sandbox only) or consolidated (long-term).

Keeping the sensory key and the field position apart lets the field move concepts without breaking recognition.

**Each step:**
1. **Observe** (§2).
2. **Recognize.** For each observation o, find the elementary concept of that channel with the nearest pᵢ.
   - **If it is within r_new = 0.5:** its input is Iᵢ = g(i), and its key moves a little toward the observation, pᵢ ← pᵢ + 0.02 (o − pᵢ).
   - **Otherwise:** a new **candidate** is created, with p = x = o and I = g.
   - **The focus gain** g(i) is 1 if ‖xᵢ − f‖ < r_f, and 0.3 otherwise (the periphery). It is the fovea.
3. **Activation** (elementary concepts): aᵢ ← min(1, 0.8 aᵢ + Iᵢ + 0.2 Σⱼ wᵢⱼ aⱼ).
   - **The spread** sums over i's siblings, using the attention weights wᵢⱼ from the *previous* step (zero at step 0).
   - **Nodes:** each node's activation is then set to the mean of its members', deepest nodes first.
   - **The sandbox** = {i : aᵢ > 0.05}.
   - **Starting values:** every concept starts at a = ā = c = 0, with θ uniform on [0, 2π). The focus starts at f = 0.
4. **Adaptation and traces:**
   - **the change:** rᵢ = aᵢ − āᵢ;
   - **the baseline:** āᵢ ← 0.9 āᵢ + 0.1 aᵢ;
   - **the trace:** cᵢ ← 0.98 cᵢ + aᵢ;
   - **the strength:** uᵢ = 1/(cᵢ + 0.1).
5. **Attention**, among siblings in the sandbox. In 2a the queries, keys and values are the positions themselves (Q = K = V = x), and the derived versions come in 2d:

   wᵢⱼ = softmax over j ≠ i of (4 · uⱼ · ⟨xᵢ, xⱼ⟩)
6. **Prediction and error:**
   - **from the side:** p^side_i = Σⱼ wᵢⱼ rⱼ;
   - **from above** (FB+ only): p^top_i = (Σⱼ Mᵢⱼ aⱼ(t−1)) / (Σⱼ Mᵢⱼ + 10⁻⁹) − āᵢ.

     M is a long-term co-occurrence memory over *all* concepts, candidates included, so that it can start from nothing: Mᵢⱼ ← 0.99 Mᵢⱼ + 0.01 aᵢ(t) aⱼ(t−1). It is state, not weights. A deleted candidate's row and column are deleted with it.
   - **The error:** in FB+, eᵢ = rᵢ − 0.5 p^side_i − 0.5 p^top_i; in FB−, eᵢ = rᵢ − 0.5 p^side_i.

     The lateral weight is the same in both arms. Only the feedback from above differs.
7. **The focus:**

   f ← f + 0.2 · Σᵢ |eᵢ| (xᵢ − f) / Σᵢ |eᵢ| + 0.05 ξ

   with ξ ~ N(0, I₁₆). The pull term is dropped when Σ|eᵢ| = 0. **The sandbox output** is E_t = Σᵢ |eᵢ|, and the items with |eᵢ| > 0.1 are passed on.
8. **The field moves:** xᵢ ← xᵢ + 0.05 Σⱼ wᵢⱼ (xⱼ − xᵢ), for active i.
9. **Phases:** θᵢ ← θᵢ + ωᵢ + 0.3 Σⱼ wᵢⱼ aⱼ sin(θⱼ − θᵢ), for active i.
   - **The natural frequency** is ωᵢ = (2π/20)(1 + 0.1 zᵢ), with zᵢ ~ N(0, 1) drawn once, when the concept is created.
10. **Pair locks:** for each sibling pair that is active together, Lᵢⱼ increases by 1 if cos(θᵢ − θⱼ) > 0.9, and otherwise Lᵢⱼ ← 0.9 Lᵢⱼ. A pair not active together keeps its value.

---

## 4. Stage 2a: families and consolidation

**Candidate families.** Every 500 steps, the candidate families are the connected components, of size 2 or more, of the graph of sibling pairs with Lᵢⱼ ≥ 50.

**Consolidation** runs every T_c = 500 steps, and also at the start of each quiet scene. It uses my continuation test.

- **The contexts:**
  - **recent:** snapshots of all activations at the starts of the last 5 non-quiet scenes;
  - **anchor:** snapshots at the starts of the first 5 non-quiet scenes after step 1000, fixed for the rest of the run.
- **Imagination.** From a context, run steps 3–9 for k = 20 steps with no input.
  - **The drive:** the input term Iᵢ is replaced by long-term memory's expectation, Êᵢ = Σⱼ Mᵢⱼ aⱼ(t−1) / (Σⱼ Mᵢⱼ + 10⁻⁹), so the field runs forward on what it has learned to expect.
  - **The focus noise** comes from a separate stream, reset to the same seed for every comparison.
  - **The record:** each step, the most active concept (ties go to the lower index). That sequence is Cont_k.
  - **Imagination changes nothing:** it runs on a copy of the state.
- **The distance:** d = the maximum, over all 10 contexts, of the fraction of the 20 steps where two sequences differ (the worst case, p = ∞).
- **The candidates:**
  - **An elementary candidate** is compared with itself against without itself. It is consolidated if d > δ_c = 0.05. A candidate not consolidated within 2 consolidation runs is deleted.
  - **A candidate family** is compared with its members' activations tied to their mean at each step, against untied. If d > δ_c, the family becomes a node:
    - its members get the node as parent, and interact only with each other;
    - the node joins the members' former field, with p and x equal to the means of its members' values.
- **What 2a leaves out,** for 2d: no gate on changes, no splitting, no regrouping and no pruning.

---

## 5. Stage 2a: checks (they must pass before any scored run)

- **T1, the known mathematics.**
  - **With habituation and inhibition off** (u ≡ 1, and no p^side), the 28 regular and domain concepts end within 0.1 of one common point, in at least 9/10 seeds.
  - **With them on,** at least 4 clusters of x remain separate, in at least 9/10 seeds. Clusters are single-linkage at distance 0.3.
- **T2, the retina's test.**
  - **The setup:** run FB+ to step 5000. Then present one regular scene, fixed and endless, with the focus frozen (the 0.2 pull and the 0.05 noise both set to 0).
  - **Pass if** the mean of E_t over steps 150–200 after freezing is below 10 % of its mean over the 50 steps before freezing.
- **T3, determinism:** the same seed gives a byte-identical output.
- **T4, the metaphor measure on known answers:**
  - **A known relabelling:** a random symmetric 4 × 4 weight matrix against a copy relabelled by a known map gives d = 0 at that map, and at every map in the same dihedral class when the matrix has that symmetry.
  - **No match:** against an unrelated random matrix, d > 0 at every map.

---

## 6. Stage 2a: arms and measures

**Arms:** FB+ (main) and FB−, with 10 seeds each, 0–9. **T1** uses separate runs with habituation and inhibition off.

**Measures, at the end of each run:**
- **pairs bound,** out of 8: the number of k for which oₖ's concept and sₖ's concept share an ancestor node other than the root, at any level of the nesting. If oₖ or sₖ has more than one concept, the most often recognized one is used;
- **top-level families:** the number of nodes in the root field;
- **mean E_t:** over the whole run;
- **candidates:** the share created that were deleted unconsolidated;
- **the metaphor measure.** W_A is the 4 × 4 matrix softmax over j ≠ i of (4⟨xᵢ, xⱼ⟩), computed from the final positions of the concepts for a₁ … a₄ with u ≡ 1. W_B and W_C are built the same way, and d(A → B) = min over the 24 one-to-one maps g of the mean of (W_A − g\*W_B)⁺ over the entries.

  If a domain item has more than one concept, the most often recognized one is used.

---

## 7. Stage 2a: predictions by Milo's Claude (recorded 2026-11-26 02:31 UTC, before any stage 2 code)

These are mine (Claude's), with my confidence for each.

- **F1, pairs bind without a caregiver.** In FB+, at least 6 of the 8 object–sound pairs are bound, in at least 8/10 seeds. *Medium.*
- **F2, no collapse.** In FB+, at least 4 top-level families remain at the end, in 10/10 seeds. *Medium.*
- **F3, feedback from above reduces the error.** The mean E_t is lower in FB+ than in FB−, in at least 8/10 paired seeds. *Medium.*
- **F4, consolidation discards noise.** At least half of all candidates created are deleted unconsolidated, in at least 8/10 FB+ seeds. *Low-medium.*
- **Q10, re-registered, the metaphor by structure alone.** This replaces v0.2's Q10, because attention weights are symmetric here, so the cycle's direction is invisible (§1, lesson 3).
  - **The right maps** are the 8 of the dihedral class of aᵢ ↔ bᵢ (4 rotations and 4 reflections), out of 24. Chance is 8/24 per seed.
  - **The alignment:** the minimizing map for d(A → B) is one of those 8, in at least 7/10 FB+ seeds.
  - **The control:** min d(A → B) < min d(A → C), in at least 8/10 FB+ seeds.

  *Medium-low.*

### Milo's predictions ✍️

*(blank: Milo's to fill in before any run, or to leave empty)*

---

## 8. Stage 2a: what is built in, and the holes

- **Built in:**
  - **co-occurrence:** pairs co-occur by construction. F1 tests whether synchrony and consolidation *find* it;
  - **ring structure:** domains A and B share a cyclic order by construction;
  - **T1** restates known mathematics.
- **The outside ingredient** is declared:
  - the continuation definition (the most active concept over 20 steps);
  - the identity transform at the boundary;
  - the constants above.
- **The holes:**
  - The world is tiny.
  - Elementary concepts' keys pᵢ adapt toward observations, so they move. That is state, not weights, but it is a form of in-life learning, declared.
  - Consolidation's continuation test is one operationalization of my 2026-08-26 test among several.
  - There are 10 seeds per arm.

---

## Amendment 1, recorded 2026-11-26 at 02:36 UTC, before any stage 2 code was run

**What was found while writing the code.** The law of §3 has no repulsion in the field positions x.
- **Habituation** enters only *inside* the softmax, so it reweights attention, but the pull's total strength is unchanged.
- **The lateral inhibition** (p^side) enters only the error and the focus, never x.

So co-active concepts can only attract each other. Over 50 000 steps, the carry-over of activation between scenes would merge everything. v0.1–v0.3 assumed a repulsion ("repulsion comes out of these two terms") that the equations do not contain.

**The fix,** using the principle already in the plan, that synchrony decides attraction, and anti-phase acts as repulsion. Step 8 becomes:

xᵢ ← xᵢ + 0.05 Σⱼ wᵢⱼ cos(θⱼ − θᵢ) (xⱼ − xᵢ), followed by rescaling xᵢ to length 2 if ‖xᵢ‖ > 2.

- **Phase-locked concepts attract.** Concepts in anti-phase repel. Concepts whose phases drift relative to each other average out, to roughly no force.
- **Habituation** still enters through w.

**Changes that follow from it:**
- **T1's "off" condition** becomes: the phase factor replaced by 1, and u ≡ 1. Its expected outcome is unchanged: everything merges.
- **T1's "on" condition** is the main law.
- **The predictions** F1–F4 and Q10 are unchanged. They were written assuming a repulsion existed.

**A second fix, found while writing the code: the continuation measure.** Activations are capped at 1, so in imagination many concepts tie at a = 1. The "most active concept" of §4 is then decided by the tie rule, the same with and without a candidate, and nothing could ever be consolidated.
- **Cont_k is redefined** as the sequence of *sets* of active concepts (a > 0.05) over the k = 20 imagined steps.
- **Elementary candidates:** the two sides are compared on the sets *excluding the candidate itself*. The question is whether its presence changes what *else* the field does. The per-step distance is 1 − Jaccard, and d = the maximum over contexts of the mean over the steps.
- **Families:** the full sets are compared.
- **What does not change:** the threshold δ_c = 0.05 and everything else.

**Further choices** [as coded]:
- **Imagination's starting state:** the context snapshot's activations; the current x, θ, c and ā; attention weights starting at zero.
- **Concepts not yet existing** when a snapshot was taken start at a = 0.
- **Membership:** when a family becomes a node, its candidate members become consolidated with it. If a deleted candidate was a node member, it is removed from the node, and a node left with no members is deleted.
- **When families are computed:** every 500 steps. A consolidation at the start of a quiet scene tests the most recent list.
- **T1's separate runs** use seeds 100–109 for both conditions, so that its "on" condition is not the scored FB+ runs.

**Implementation choices, declared now** [as coded]:
- **The spread** in step 3 uses the previous step's activations aⱼ, as well as its weights, so the update is synchronous.
- **Ties** in the most-active concept go to the lower concept id. Ties in the best metaphor alignment go to the first map in lexicographic order of (g(1), g(2), g(3), g(4)).
- **The metaphor matrices** include the diagonal as zero, and the mean in d is over all 16 entries.
- **The streams.** Each run has one random stream for the world and the saccade noise (seed 1 000 003·(s + 1) + 17·arm). Imagination noise comes from its own stream, seeded 7 777 + the consolidation-run index, identical for the two sides of every comparison.

## Amendment 2, recorded 2026-11-26 at 02:41 UTC, after a smoke test and before any check or scored run

**What the smoke test was:** one FB+ world (seed 0), 5 000 steps, run only to test that the code compiles and to time it. It was not a check, and not scored.

**What it showed:** consolidation as frozen deletes almost everything. 128 of the 130 concepts created were deleted, the same patterns were re-created again and again, and no families formed. There are two causes:
1. **Saturation.** In imagination, long-term memory's expectation lifts nearly every concept above a = 0.05. So the *sets* of active concepts are the same with and without any candidate, and every candidate looks redundant.
2. **The window.** "Deleted if not consolidated within 2 consolidation runs" is about 250–500 steps, but an object recurs on average only once every ~670 steps. So real concepts are deleted before they can recur, and their memory goes with them.

**The amendment** (the only one I will make on the strength of this test). Whatever the checks show next is reported as it stands.
- **Continuations compare activation levels,** not sets.
  - **The per-step distance:** Σⱼ |aⱼ^with − aⱼ^without| / Σⱼ (aⱼ^with + aⱼ^without), over every concept j except the candidate under test (all concepts, for a family). It is 0 when both sums are zero.
  - **d** = the maximum over contexts of the mean over the 20 steps. δ_c = 0.05 is unchanged.
- **The deletion window is in time.** An elementary candidate is deleted at the first consolidation run at which it is still unconsolidated, and was created at least 2 000 steps earlier. That is about three average recurrences.

**What does not change:** the predictions F1–F4 and Q10 and their thresholds. **F4** (at least half the candidates deleted) was written for the old rule. It is kept as registered, and will be read in that light.

## Run log (appended; nothing above it changed)

**2026-11-26, 03:10 UTC: checks T1–T4,** with Amendments 1 and 2 in force (`results\stage2a\checks.txt`; 1 751 s). **5 pass, 2 fail.**
- **T4a, T4b, T4c pass.** The metaphor measure recovers a known relabelling exactly, gives d > 0 against unrelated matrices, and finds exactly the 8 dihedral maps for a symmetric ring.
- **T3 passes:** determinism, with identical fingerprints.
- **T2 passes,** the retina's test. With the focus frozen and the scene fixed, the sandbox's output falls to 2.25 % of its level before freezing.
- **T1 "off" fails as coded, though the collapse itself happened.** The 28 pattern concepts' largest distance to their common centre was 0.000–0.068 in every seed, well under 0.1. The check also requires all 28 concepts to exist at the end, and in no seed did all 28 have a live concept. Some had been deleted by consolidation.
- **T1 "on" fails, and this is the real result.** The main law also collapses: 1 cluster in 9 seeds, and 2 in one.

  Amendment 1's phase-signed coupling does not keep families apart. Concepts that are often co-active also lock in phase, so they attract. The spread of activation keeps neighbours co-active, and the carry-over between scenes links everything.

**Consequence.** By §9, the checks must pass before any scored run, so **the scored arms (F1–F4, Q10) are not run.** I said in Amendment 2 that I would not adjust further on the strength of a test, so no new amendment is made here. Any fix is a new version (v0.4), decided with Milo, with its predictions registered again.

## 9. Records

- **Code** goes in `world-os\src\WorldOS2a.cs`, with run scripts in `world-os\run\` and outputs in `world-os\results\stage2a\`, listed in `CODE-INDEX.md`.
- **Order of work:**
  1. code;
  2. T1–T4;
  3. the scored arms;
  4. scoring, by code written before the arms are run.
