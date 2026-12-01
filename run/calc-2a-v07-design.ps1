# calc-2a-v07-design.ps1 - the design calculations of STAGE-2_design_v0.7 (2026-11-26), known mathematics only, no world.
# For the old (sigma 0.5, r0 0.3) and the new (sigma 1, r0 re-derived) kernels it prints:
#  1. r0 from 1/r0^2 - 1/sigma^2 = 7.11 (v0.6's value), so that d*(t) is unchanged for every t;
#  2. d*(t) for the t values of v0.6 section 1;
#  3. the kernel k and the net pair coefficient f(d) = t k(d) - beta exp(-d^2/2r0^2) at the birth distances seen in the G2 diagnosis;
#  4. an isolated pair (t = 0.98) started 1.8 apart: steps until it is within 1 % of d*, under d <- d (1 - 2 eta f(d));
#  5. the square ring's equilibrium (neighbours t = 0.94, opposites t = -0.46: f_n(a) + f_o(a sqrt 2) = 0), and the regular tetrahedron (t = 0.8);
#  6. the metaphor read-out of the square (W = softmax(4<x,x>), equal norms) and its distance to a uniform domain, mean (W_A - U)+.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\calc-2a-v07-design.ps1"
# Output: world-os\results\stage2a-v07\design-calcs.txt
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v07"
if (-not (Test-Path $out)) { New-Item -ItemType Directory -Path $out | Out-Null }
$IC = [Globalization.CultureInfo]::InvariantCulture
function F([double]$v, [int]$n) { return $v.ToString("F$n", $IC) }
$beta = 2.0; $eta = 0.05; $gap = 1.0 / (0.3 * 0.3) - 1.0 / (0.5 * 0.5)
$sb = New-Object Text.StringBuilder
[void]$sb.AppendLine("Design calculations for stage 2a v0.7 (known mathematics, no world). beta = 2, eta = 0.05, 1/r0^2 - 1/sigma^2 = " + (F $gap 4))
foreach ($sigma in @(0.5, 1.0)) {
    $r0 = 1.0 / [Math]::Sqrt($gap + 1.0 / ($sigma * $sigma))
    $k = { param($d) [Math]::Exp(-$d * $d / (2 * $sigma * $sigma)) }
    $f = { param($d, $t) $t * [Math]::Exp(-$d * $d / (2 * $sigma * $sigma)) - $beta * [Math]::Exp(-$d * $d / (2 * $r0 * $r0)) }
    $dstar = { param($t) [Math]::Sqrt(2 * [Math]::Log($beta / $t) / $gap) }
    [void]$sb.AppendLine("")
    [void]$sb.AppendLine("sigma = " + (F $sigma 2) + ", r0 = " + (F $r0 4))
    $line = "  d*(t):"; foreach ($t in @(0.98, 0.94, 0.80, 0.50, 0.10)) { $line += "  t " + (F $t 2) + " -> " + (F (& $dstar $t) 4) }; [void]$sb.AppendLine($line)
    [void]$sb.AppendLine("  at birth distance d: kernel k(d), net coefficient f(d) for t = 0.98, f(d) * d (the pull per unit eta), and the push f * d from one object at that distance (t = -0.98)")
    foreach ($d in @(0.95, 1.2, 1.41, 1.5, 1.6, 1.84, 2.0)) {
        $kv = & $k $d; $fv = & $f $d 0.98; $pv = & $f $d (-0.98)
        [void]$sb.AppendLine("    d " + (F $d 2) + ": k " + (F $kv 4) + ", f " + (F $fv 4) + ", pull " + (F ($fv * $d) 4) + ", push " + (F ($pv * $d) 4))
    }
    # 4. isolated pair from 1.8
    $ds = & $dstar 0.98; $d = 1.8; $n = 0
    while ([Math]::Abs($d - $ds) -gt 0.01 * $ds -and $n -lt 1000000) { $d = $d * (1 - 2 * $eta * (& $f $d 0.98)); $n++ }
    [void]$sb.AppendLine("  isolated pair, t = 0.98, from 1.8: within 1 % of d* = " + (F $ds 4) + " after " + $n + " co-active steps")
    # 5. square ring: bisection on g(a) = f(a, 0.94) + f(a sqrt2, -0.46), negative below the root, positive above
    $lo = 0.2; $hi = 1.5
    for ($i = 0; $i -lt 200; $i++) { $mid = 0.5 * ($lo + $hi); $g = (& $f $mid 0.94) + (& $f ($mid * [Math]::Sqrt(2)) (-0.46)); if ($g -lt 0) { $lo = $mid } else { $hi = $mid } }
    $a = 0.5 * ($lo + $hi)
    [void]$sb.AppendLine("  isolated square ring (neighbours t 0.94, opposites t -0.46): neighbours " + (F $a 4) + ", opposites " + (F ($a * [Math]::Sqrt(2)) 4))
    [void]$sb.AppendLine("  regular tetrahedron (domain C, every pair t 0.80): side d*(0.80) = " + (F (& $dstar 0.80) 4))
    # 6. read-out: equal norms, logits 4<xi,xj> differ by 2 (d_o^2 - d_n^2) = 2 a^2 between a neighbour and the opposite
    $e = [Math]::Exp(2 * $a * $a); $wn = $e / (2 * $e + 1); $wo = 1 / (2 * $e + 1)
    $sA = (8 * [Math]::Max(0.0, $wn - 1.0 / 3)) / 16
    [void]$sb.AppendLine("  read-out of the square, W = softmax(4<x,x>), equal norms: neighbour " + (F $wn 4) + ", opposite " + (F $wo 4) + "; d against a uniform domain, mean (W_A - U)+ = " + (F $sA 4))
}
[void]$sb.AppendLine("")
[void]$sb.AppendLine("Run at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'"))
$text = $sb.ToString()
[IO.File]::WriteAllText((Join-Path $out "design-calcs.txt"), $text, (New-Object Text.UTF8Encoding($false)))
$text
