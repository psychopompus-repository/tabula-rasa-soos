# World OS stage 1: results (unsealed 2026-11-26, 02:05 UTC)

**The outputs:** `verdicts.txt` (Milo's Claude's P1–P7), `verdicts_alisha.txt` (Alisha's Q1–Q6), and `q7_rerun.txt` (her Q7).

**Checks:**
- **The seal** was verified before scoring: 91 files unchanged since 2026-11-23 05:21 UTC.
- **The Q7 rerun** of arm A reproduced all 20 sealed sample and switch files byte for byte.

**The scoring:** the definitions were frozen at 02:05 UTC (`SCORING-DEFINITIONS_2026-11-26.md`). That was before the default date offered to Alisha (2026-11-29), because Milo chose to proceed.

## Scores

**Milo's Claude: 6 of 9 checks pass.**

| | Prediction | Result |
|---|---|---|
| P1 | A survives, and memory is ≥ 80 % full within 200 generations | **PASS** 10/10 |
| P2 | A's b-fraction tracks the context | **PASS** 10/10 |
| P3 | B has ≤ half A's non-viable births | **PASS** 10/10 (built in: B's share is exactly 0) |
| P4 | B's b-fraction swing is smaller than A's | **PASS**, but only just: 8/10, at the threshold |
| P5 | C loses its gate (< 50 % still checking) | **PASS** 8/10 |
| P6 | B's correspondence to the ancestor > A's | **PASS**, but only just: 8/10, at the threshold (see the caveat below) |
| P7 | the mean length ends in [30, 50] | **FAIL** in all three arms, 0/10 each: lengths end around 20–25 |

**Alisha: 4 of 10 checks pass** (counting both readings of Q2, Q3 and Q6), **plus Q7.**

| | Prediction | Result |
|---|---|---|
| Q1 | A dies out in ≥ 5/10 runs | **FAIL**: 0/10 died out, in any arm |
| Q2 | in C, most still check | **FAIL**, strict (2/10) and loose (mean share 0.203) |
| Q3 | B improves slowly | **FAIL** strict (B improved 70 %, not 2–20 %); **PASS** loose (B improved, but less than A: 0.703 against 0.714) |
| Q4a | A learns the H-fast steps most | **PASS** (medians: A 0.527, C 0.474, B 0.217) |
| Q4b | B stays mostly L-fast | **PASS** (0.217) |
| Q4c | C, if it loses the check | reported only: the 8 runs that lost it, median 0.474; the 2 that kept it, 0.458 |
| Q5 | fastest: A, then C, then B | **FAIL**. The order was A (73.5) < B (76.3) < C (79.8). A < C ✓, A < B ✓, C < B ✗ |
| Q6 | closest to the first creature: B, then C, then A | **PASS** on correspondence (B 1.000, C 0.985, A 0.979); **FAIL** on edit distance (B 25 < A 29 < C 30) |
| Q7 | in A, a creature faster in both weathers | **PASS**, in 10/10 A runs, and very early (the first by clock 2 608 to 80 222) |

## What the runs show

1. **Every world got about 70 % faster, with or without the gate.** The average copy time fell from 257 (the ancestor) to 74–80. Most of this came from **shortening**: genomes fell from 40 cells to about 20–25. A shorter copy is faster in *both* contexts, so it loses nothing anywhere, and the gate lets it through.

   So the gate does not freeze improvement. **It freezes only incomparable changes:** specializations that gain in one context and lose in the other. That is exactly what the dominance rule says on paper, and now it is visible in a population.
2. **Specialization was damped, not stopped.** B's b-fraction still tracked the context in 74–90 % of pairs, but with a smaller swing than A's in 8 of 10 paired seeds (P4, at the threshold). My P4 called this "freezes adaptation"; "damps specialization" is the accurate wording.
3. **The inherited gate erodes.** At the end of C's runs, 8 of 10 had under half their creatures still checking (mean 0.20). The gate costs the parent time, and its benefit is shared by the whole well-mixed population. With the gate lost, C ended *slower* than B (79.8 against 76.3).
4. **No world went extinct** (30/30 survived), and memory filled within 14–87 generations.
5. **P7 was wrong.** I reasoned that point substitutions change length only through templates. In fact template mutations change length easily, and shortening is strongly favoured. The plumbing test had already hinted at this. P7 was registered with low confidence.

## A caveat on "correspondence to the ancestor" (P6 and Q6)

The measure is d(ancestor → X): how much of *what the ancestor could do* X has lost. A creature that is faster than the ancestor everywhere has lost nothing, so d = 0 and 𝒞 = 1. B scores exactly 1.000 because its gate refuses any loss at each step. So in this world, 𝒞(ancestor → X) means *kept the ancestor's abilities*, not *resembles the ancestor*.

Read as resemblance of code (Q6's second reading), B is still the closest (edit distance 25), but A and C swap places. P6's pass and Q6's first-reading pass should both be read with this in mind.

## What this says about parent-gated reproduction

- **A gate that refuses only loss** lets through every improvement that is better everywhere, and damps changes that trade one context against another.
- **When the gate is inherited,** it is mostly lost under these conditions. There is no spatial structure, and the parent pays the full price.
- **The next stage, the portfolio,** releases incomparable children in proportion, instead of refusing them. It targets exactly what the gate damps.

**Not yet done:** these results have not been sent to Alisha.
