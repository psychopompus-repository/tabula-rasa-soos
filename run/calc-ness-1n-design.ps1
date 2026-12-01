# calc-ness-1n-design.ps1 - design calculations for NESS stage 1N, design v0.2 (2026-11-28). Known math only, no world is run.
# Mean-field model (stated in the design, section 3):
#   energy quanta: 1 instruction time unit = Q quanta; replication costs cbar quanta per cell (ancestor: 171/40 units in L, 338/40 in H).
#   per-cell income a (S2: a = J_in / C, C = occupied code cells); per-cell upkeep u(age) = u0 + age/A (age in rounds).
#   an energy-limited organism of length L earns (a - u(t)) L per round; it dies when u(t) reaches a (no store to spare).
#   offspring per life = integral_0^{A(a-u0)} (a - u0 - t/A) dt / cbar_eff = A (a - u0)^2 / (2 cbar_eff)  [length-neutral]
#   steady state: one offspring per life  =>  a* = u0 + sqrt(2 cbar_eff / A),  lifespan = sqrt(2 cbar_eff A),  C* = J_in / a*.
#   arm B: the sandbox is charged to the parent, so cbar_eff = cbar + (cbarL + cbarH) when the parent has lived both contexts.
# Usage: powershell -NoProfile -File calc-ness-1n-design.ps1   Output: world-os\results\stage1N\design-calcs.txt
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$out = Join-Path (Split-Path -Parent $here) "results\stage1N"
New-Item -ItemType Directory -Force $out | Out-Null
$inv = [Globalization.CultureInfo]::InvariantCulture
function Format-Num($x, $d = 2) { [math]::Round($x, $d).ToString($inv) }

$M = 65536; $Q = 100; $L0 = 40
$cL = 171.0 / 40 * $Q; $cH = 338.0 / 40 * $Q          # quanta per cell per replication (steady cycle)
$u0 = 5.0                                              # base upkeep, quanta per cell per round
$life = 200.0                                          # target lifespan in rounds for the ungated ancestor in L
$A = $life * $life / (2 * $cL)                          # rounds per +1 quantum of upkeep per cell
$target = 0.40                                         # target occupancy of code cells in L, arm A
$aL = $u0 + [math]::Sqrt(2 * $cL / $A)
$Jin = [math]::Round($aL * $target * $M)

$lines = @()
$lines += "NESS stage 1N design calculations (v0.2), run " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'")
$lines += "Constants: M = $M cells, Q = $Q quanta per time unit, u0 = $u0, target lifespan $life rounds, A = " + (Format-Num $A 3) + " rounds per quantum, J_in = $Jin quanta per round"
$lines += "Replication cost per cell: L " + (Format-Num $cL 1) + ", H " + (Format-Num $cH 1) + " quanta"
$lines += ""
$lines += "case | cbar_eff | a* (quanta/cell/round) | lifespan (rounds) | C* (cells) | occupancy | organisms at L=40 | young replication period (rounds)"
$cases = @(
  @("A, context L", $cL), @("A, context H", $cH),
  @("B, context L, parent lived both", ($cL + $cL + $cH)), @("B, context H, parent lived both", ($cH + $cL + $cH))
)
foreach ($case in $cases) {
  # note: PowerShell names are case-insensitive, so loop variables must not reuse $A, $C, $M, $L etc.
  $ce = [double]$case[1]; $aStar = $u0 + [math]::Sqrt(2 * $ce / $A); $lf = [math]::Sqrt(2 * $ce * $A); $cStar = $Jin / $aStar
  $lines += "{0} | {1} | {2} | {3} | {4} | {5} | {6} | {7}" -f $case[0], (Format-Num $ce 1), (Format-Num $aStar 3), (Format-Num $lf 1), (Format-Num $cStar 0), (Format-Num ($cStar / $M) 3), (Format-Num ($cStar / $L0) 0), (Format-Num ($ce / ($aStar - $u0)) 1)
}
$lines += ""
# energy budget at steady state, arm A in L: age distribution uniform on [0, lifespan] (one offspring per life, fixed lifespan)
$cellsL = $Jin / $aL; $meanU = $u0 + ($life / 2) / $A; $upk = $meanU * $cellsL; $spend = $Jin - $upk
$lines += "Budget, arm A in L: upkeep " + (Format-Num $upk 0) + " quanta/round (" + (Format-Num (100 * $upk / $Jin) 1) + " % of influx), spending " + (Format-Num $spend 0) + " quanta/round = " + (Format-Num ($spend / $Q) 1) + " time units/round"
$lines += "  The time slice is 20 units per organism per round; income per young organism at L=40 is " + (Format-Num ($aL * $L0) 0) + " quanta = " + (Format-Num ($aL * $L0 / $Q) 1) + " units, so the organism is energy-limited (well under 20)."
$lines += "  Energy-limited for lengths up to L = " + (Format-Num (20 * $Q / ($aL - $u0)) 0) + " cells (above that the time slice binds, and length-neutrality ends)."
# world clock scaling: stage 1 had ~1475 organisms; world time per generation ~ N * 171 units
$N1 = 0.9 * $M / 40; $N1N = $cellsL / $L0; $ratio = $N1N / $N1
$lines += ""
$lines += "World clock: stage 1 ran about " + (Format-Num $N1 0) + " organisms; 1N about " + (Format-Num $N1N 0) + " (ratio " + (Format-Num $ratio 3) + ")."
$lines += "  To keep stage 1's ~50 generations per dwell and ~8000 generations per run, scale tau and the run length by the ratio:"
$lines += "  tau = " + (Format-Num (1.25e7 * $ratio) 0) + " units, run length = " + (Format-Num (2e9 * $ratio) 0) + " units."
# starting store for the ancestor: one replication without income, plus 20 %
$lines += ""
$lines += "Ancestor starting store: 1.2 x one replication in H = " + (Format-Num (1.2 * $cH * $L0) 0) + " quanta."
# relaxation (source cut): a store s with upkeep u per cell lasts s/(uL) rounds
$lines += "Relaxation check N-S5: with the source cut, an organism of length L with store s dissolves within s/(u0 L) rounds, at most; aging only shortens it."
[IO.File]::WriteAllText((Join-Path $out "design-calcs.txt"), ($lines -join "`r`n"), (New-Object Text.UTF8Encoding($false)))
$lines -join "`r`n"
