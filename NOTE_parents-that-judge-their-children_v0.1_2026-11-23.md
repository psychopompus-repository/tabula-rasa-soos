# Parents that judge their children: reproduction gated without a single score

*Note v0.1 · 2026-11-23 · for development, possibly with Alisha Rigsby. It is not an article yet.*

---

## 1. The idea in one paragraph

In my artificial-life world, no organism can change its own code. It can only write its child's.
- **The test.** Before a child is released, it is run in a sandbox in every context its parent has actually lived through.
- **The rule.** It is released only if it loses nothing its parent had, within a small tolerance. No single score is involved: being better in one context does not pay for being worse in another.
- **Who judges.** The check can be built into the world's physics, or carried as an instruction in the inherited code itself, where mutation can remove it and selection decides whether it survives.

So a lineage can improve only through what it allows its children to be.

## 2. The mechanism, precisely

The full design is `STAGE-0-1_design_v0.1_2026-11-22.md` (§5).

- **The candidate.** The child is the proposed change. The world runs the child's code alone, in a private memory with no copy noise, in each context c the parent has lived through. It measures t_child(c), the time to the child's first successful division.
- **Correspondence.** d(parent → child) = max over those contexts of (ln t_child(c) − ln t_parent(c))⁺.
  - This is my correspondence distance with a worst-case collapse (p = ∞).
  - 𝒞 = e^(−d) is the correspondence between parent and child.
- **The gate.** The child passes if d ≤ δ, with δ = 0.05: at most about 5 % slower than its parent, in any context the parent has seen.
- **The price.** The sandbox time is charged to the parent, so judging one's children is costly.
- **Three versions of the world:**
  - **A:** no gate;
  - **B:** the gate as physics, which cannot be lost;
  - **C:** the gate as an inherited instruction, which can be lost.
- **One departure from my self-update gate,** declared before any run. My gate for a system changing itself (*Improvement Without a Single Score*) also requires the change to beat the old state somewhere. For reproduction that would block every faithful copy. So here the gate only refuses loss.

## 3. What already exists: a literature check

Searches were made on 2026-11-23. This is a search, not a proof of novelty, and everything below should be read in full before it is cited.

| Prior work | What it does | How it differs from this |
|---|---|---|
| **Brood selection** (Altenberg, 1993–94; Tackett and Carmi, 1994) | Parents produce a brood, and a cheap test culls it before the survivors enter the population. The motive is to save the parents' investment in weaker offspring | The closest idea. But the culling is a single fitness score, applied by the algorithm, not inherited by the organisms. There are no contexts and no dominance |
| **Offspring pre-selection** in evolutionary algorithms, including surrogate-model pre-screening | Promising offspring are picked out before environmental selection, often by a surrogate or a classifier | A scalar or a classifier, chosen by the designer, and outside the organisms |
| **Minimal-criterion novelty search** (Lehman and Stanley, 2010; minimal-criterion coevolution; Soros, Cheney and Stanley, 2016, on how strict the criterion is) | An individual must meet a minimal criterion to be allowed to reproduce | A fixed viability threshold, not a comparison with one's own parent. Imposed by the algorithm |
| **Avida's sterilization of unstable copiers** (the STERILIZE_UNSTABLE setting; organisms die after 20L instructions without dividing) | The world checks copying accuracy, and sterilizes organisms that cannot copy themselves perfectly | A fidelity check, imposed by the world. Closest to version B, but it judges copying, not what the child can do |
| **The Gödel machine** (Schmidhuber, 2003–07) and **the Darwin Gödel Machine** (Zhang et al., 2025) | A self-modification is accepted only if it is proven to be better (Gödel), or if it scores well on benchmarks, with an archive of variants kept (Darwin) | The system modifies *itself*, and judges by one score or one proof. The archive resembles my portfolio, but the acceptance rule is a score |
| **Developmental selection and selective embryo abortion** (Buchholz, 1922; the review by Korbecka, Klinkhamer and Vrieling, 2002; the "relaxed filter stringency" hypothesis in humans) | Mothers may abort or neglect offspring of low quality | The biological precedent for parents filtering offspring. The evidence that it tracks offspring quality is mixed |
| **The evolution of mutation rates and proofreading** (Kondrashov, 1995; recent work on the speed–accuracy trade-off of proofreading polymerases) | Fidelity has a direct cost, and errors have a delayed one. Their balance sets the mutation rate, and mutators can spread by hitchhiking | The theory that version C tests in a new form: whether a costly filter on offspring survives selection |

**What appears new, as far as I found.** Four elements together:
1. **No organism can write its own code.** All change passes through the gate on its offspring.
2. **The gate has no single score.** It is dominance across contexts, measured as a correspondence distance.
3. **The contexts are the parent's own life,** not a test set chosen by the designer.
4. **In version C, the gate is inherited code,** so whether a lineage keeps its own quality control can be watched as it evolves.

Each element has relatives. I found none that combines them.

## 4. What the first runs will test

These predictions were registered on 2026-11-22, before any code (design §8):
- **The gate filters bad children.** At most half the non-viable births of version A (P3, mostly built in).
- **The gate freezes adaptation.** A parent that has lived through both contexts blocks almost every specializing mutation, so the lineage adapts worse to context changes than with no gate (P4). This echoes my lineage experiment E1, where the gate alone was frozen by incomparability.
- **Selection erodes an inherited gate,** because its cost falls on the parent while its benefit is shared by everyone (P5).
- **The gate preserves identity.** Correspondence to the ancestor stays higher with the gate (P6).

**Status.**
- The code is written, and the sanity checks pass (an exact copy, determinism, and the derived replication times 174 and 340).
- A plumbing test at 1 % of the run length is disclosed in the design's run log. It already showed genomes shrinking, and version C losing its gate early.
- **The 30 scored runs have not been made.**

## 5. Why it could matter beyond this world

- **The self-improvement problem.** It is the question of how a system should judge its own changes, moved to the point where change actually happens: between a parent and its child. The rule *refuses loss in any lived context* instead of maximizing a score, and so avoids the Goodhart failure that a single score invites.
- **Quality control as an evolved trait.** If version C keeps its gate under some conditions and loses it under others, those conditions say when a self-improving lineage can afford to judge itself.
- **The frozen-gate result,** if P4 holds, is itself useful. A gate that only refuses loss cannot adapt across incomparable contexts. The natural fix, keeping incomparable children as a portfolio instead of refusing them, is the next stage, and it is the same fix my lineage experiments supported.

## 6. Open questions to develop

1. **Novelty.** Does anything in the evolving-mutation-rate, kin-selection or developmental-selection literature already combine these elements? This is a reason to ask Alisha's vault.
2. **The portfolio stage:** release incomparable children in Kelly proportions instead of refusing them.
3. **Space and kin.** In a world where the benefit of a parent's gate stays local, does the inherited gate survive?
4. **The tolerance δ, inherited.** Lineages that evolve their own strictness, and how it relates to the "relaxed filter stringency" hypothesis.
5. **Two-generation sandboxes.** A one-generation test passes a child whose own child is sterile.
6. **The single-system counterpart** (added 2026-11-26, from the analysis of the imported September–October sessions; see `REGISTER_carry-forward_2026-11-26.md`).
   - **The result.** In my M2 toy, a system that revises its own parameters to become more predictable to itself drives its damping to zero in finite time. That is a dark room, with no interior optimum. Those sessions proposed five requirements for any self-revision term:
     1. it is local, with no target term;
     2. it is bounded;
     3. its loop gain is below 1;
     4. it beats the dark-room baseline;
     5. it declares its contexts.
   - **The question.** Does the parent's gate meet the same five when seen as a self-revision rule of the lineage? It is local (one parent, one child). It has no target term, since it only refuses loss. It declares its contexts (the parent's lived ones). Whether a lineage under the gate beats a gate-free lineage on measures the gate does not itself use is the analogue of requirement 4, and the stage 1 scoring may already answer it.

## Sources found in the search (2026-11-23)

- Brood selection: https://gpbib.cs.ucl.ac.uk/gp-html/Tackett_1994_broodGP.html ; Altenberg's emergent-phenomena paper: https://typeset.io/pdf/emergent-phenomena-in-genetic-programming-18p2j0efqc.pdf
- Pre-selection: https://arxiv.org/pdf/1708.01146
- Minimal-criterion novelty search: https://stars.library.ucf.edu/scopus2010/1038 ; on strictness: https://www.uvm.edu/neurobotics/pubs/pdf/2016_SorosCheneyStanley_HowTheStrictnessOfTheMinimalCriterionImpactsOpenEndedEvolution_ALIFE.pdf ; minimal-criterion coevolution: https://stars.library.ucf.edu/scopus2015/7496
- Avida: https://github.com/devosoft/avida/wiki/Avida-3-API ; on viability and the 20L rule: https://arxiv.org/pdf/1511.07959
- The Gödel machine: https://arxiv.org/pdf/cs/0309048 ; the Darwin Gödel Machine: https://arxiv.org/abs/2505.22954
- Developmental selection: https://en.wikipedia.org/wiki/Developmental_selection ; selective embryo abortion: https://en.wikipedia.org/wiki/Selective_embryo_abortion
- Mutation rates and proofreading: https://www.biorxiv.org/content/10.1101/2024.10.14.618309.full.pdf ; Kondrashov 1995: https://www.cambridge.org/core/services/aop-cambridge-core/content/view/8442F4E291A8087612FD65D8CCCC4853/S001667230003439Xa.pdf/modifiers_of_mutationselection_balance_general_approach_and_the_evolution_of_mutation_rates.pdf

## Correction (2026-12-07; appended, nothing above was changed)

**What was wrong.** The prior-work table (the row on the Gödel machine and the Darwin Gödel Machine) says that the Darwin Gödel Machine accepts a self-modification "if it scores well on benchmarks", and that "the acceptance rule is a score". That is not what the paper does.

**What the paper does** (Zhang et al., arXiv 2505.22954, v3, Algorithm 1 and Appendix C.2):
- A child agent enters the archive if it is **valid**: it still compiles and keeps its basic code-editing ability (`if c.is_valid()` in Algorithm 1). Its score does not decide admission.
- The benchmark score is used to **weight which parents are chosen** to produce the next children: a sigmoid of the score (λ = 10, α₀ = 0.5), combined with a term that favours parents with fewer children.
- So admission is a minimal criterion, and selection pressure comes from score-weighted parent choice.

**What changes in this note.**
- The Darwin Gödel Machine is closer to **minimal-criterion novelty search** (the row above it) than to a score gate: a fixed validity check for entry, plus one scalar score that steers reproduction.
- The differences from the parent's gate still hold, in a corrected form: the check is imposed by the algorithm, not inherited by the organisms; it does not compare a child with its own parent; and the pressure that remains is one benchmark score, not dominance across contexts.
- The four elements listed under "What appears new" are unchanged by this correction.

**My decision (2026-12-07).** I keep the line and correct it here, rather than withdrawing it. The text above the correction is unchanged, so the error stays visible with its date.

**Credit.** Alisha Rigsby found this error and told me on 2026-11-27. The correction above follows her reading, checked against the paper (arXiv 2505.22954, v3).
