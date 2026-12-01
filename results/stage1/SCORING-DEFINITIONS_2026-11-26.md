# Stage 1 scoring definitions, frozen before unsealing

**Frozen 2026-11-26 at 02:03 UTC,** by Milo's Claude, at Milo's instruction ("if not, let's just carry on, I cannot wait anymore"). Nothing in `results\stage1\` had been opened or scored before this. The seal (SEAL.txt, combined SHA-256 631ad258…17a6) was intact at its last check.

## Milo's Claude's predictions P1–P7

These are scored exactly as coded before any scored run: `WorldOS.Score()` in `world-os\src\WorldOS.cs`, with its operational choices written in the code's comments. Design §8 holds the wording.

## Alisha's predictions Q1–Q7

Her wording is in `ALISHA_PREDICTIONS.md` (sha256 e17b69c9…45a5). The measures below are the ones proposed to her in the email sent 2026-11-24 at 06:33 UTC, used as written.

**On the deadline, honestly.** That email said they would be used "if I don't hear from you by Sunday, 29 November". **Milo chose to proceed on 2026-11-26, before that date,** with no reply from her. If she later objects to a measure, the prediction is rescored under her reading, and both scores are reported. The sealed data cannot change.

**Where the values come from.** Each run's last row of `_samples.csv`, and `_summary.csv`. Medians are over runs. A run that went extinct (`extinct` = 1) is left out of Q3–Q6 and reported separately.

| | Her prediction | Measure | Pass if |
|---|---|---|---|
| Q1 | A dies out, in half or more of its runs | `extinct` | ≥ 5 of A's 10 runs extinct |
| Q2 strict | C: checkers win out, most still checking | `gate_exec_share` at the end | > 0.5 in ≥ 6 of C's 10 runs |
| Q2 loose | the same | the mean of `gate_exec_share` over C's runs | > 0.5 |
| Q3 strict | B improves slowly | improvement I = 1 − ((median_tL + median_tH)/2)/257, with 257 = (174 + 340)/2; the median of I over B's runs | 0.02 ≤ median I ≤ 0.20 |
| Q3 loose | the same | the same | median I(B) > 0.02 and median I(B) < median I(A) |
| Q4a | A learns the H-fast steps most | `b_frac`, the median over runs | A's is the highest of A, B and C |
| Q4b | B stays mostly L-fast | `b_frac`, the median over B's runs | < 0.5 |
| Q4c | C possibly, if it loses the check | `b_frac` in C runs with `gate_exec_share` ≤ 0.5, against > 0.5 | reported only, not scored |
| Q5 | fastest: A, then C, then B | (median_tL + median_tH)/2, the median over runs (lower is faster) | exact order A < C < B; each pair also reported |
| Q6 | closest to the first creature: B, then C, then A | `mean_C_anc`, the median over runs (higher is closer) | exact order B > C > A |
| Q6, second reading | the same | `median_edit_anc`, the median over runs (lower is closer) | exact order B < C < A |
| Q7 | in A, a copying mistake could make a creature faster in both weathers | a logged rerun of A's seeds 0–9: any organism born with sandbox t_L < 174 *and* t_H < 340 | true in at least one A run; the number of runs is reported |

**The logged rerun for Q7.** It adds only an observer counter at birth. It draws no random numbers and does not change the dynamics. It is valid only if each rerun's `_samples.csv` and `_switches.csv` are byte-identical to the sealed files, checked by SHA-256. The `_summary.csv` files differ only in their wall-clock "seconds" column.
