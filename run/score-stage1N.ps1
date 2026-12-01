# score-stage1N.ps1 - World OS stage 1N: score the registered predictions H1-H7 (design v0.2 section 8).
# Written 2026-11-28 ~05:15 UTC, while the scored runs were running and before any scored output existed.
# Scoring definitions (frozen here; the design's text is the source, these make it exact):
#   H1  per arm N-A, N-B, N-C: extinct = 0 in 10/10; code_occupancy < 0.80 at every energy sample with clock >= run/2 (10/10);
#       exhaustion share of all deaths (summary) >= 0.90 in >= 9/10. Passes only if all three hold for all three arms.
#   H2  final mean length = mean_len of the last row of <arm>_seed<k>_samples.csv; stage 1 arm A from results\stage1\armA_seed<k>_samples.csv.
#       (a) N-A > stage 1 A on the same seed in >= 8/10; (b) N-A3 < N-A on the same seed in >= 8/10. Both required.
#   H3  M (summary) > 0 in all 40 runs.
#   H4  N-A switches.csv: a pair = a row ending an L dwell followed by a row ending an H dwell (stage 1's rule); a seed passes if
#       the share of pairs with b_frac(H) > b_frac(L) is >= 0.70 (and it has at least one pair); passes if >= 8/10 seeds.
#   H5  N-C: gate_exec_share of the last samples row < 0.5 in >= 7/10.
#   H6  mean code_occupancy over energy rows with clock >= run/2: N-B < N-A on the same seed in >= 9/10.
#   H7  N-A: mean code_occupancy over energy rows with ctx = H, against ctx = L, using rows after the first 10 (the first 1e8 units,
#       the start-up), H < L in >= 8/10.
#   The drive-only null (N-A, seed 0, mu = 0) is reported next to N-A seed 0, not scored.
# Usage: powershell -NoProfile -File score-stage1N.ps1     Output: world-os\results\stage1N\verdicts.txt
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$d = Join-Path $root "results\stage1N"; $d1 = Join-Path $root "results\stage1"
$inv = [Globalization.CultureInfo]::InvariantCulture
function Get-Num($s) { $v = 0.0; if ([double]::TryParse($s, [Globalization.NumberStyles]::Float, $inv, [ref]$v)) { $v } else { [double]::NaN } }
function Read-Csv($p) { Import-Csv $p }
$runLen = 888890497.0
$out = @("Stage 1N verdicts (design v0.2 section 8), scored " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'"), "")
function Seeds { 0..9 }

# ---- H1 ----
$h1all = $true
foreach ($arm in "N-A","N-B","N-C") {
  $ext = 0; $occOk = 0; $exhOk = 0
  foreach ($k in Seeds) {
    $s = Read-Csv (Join-Path $d "${arm}_seed${k}_summary.csv")
    if ([int]$s.extinct -eq 0) { $ext++ }
    $e = Read-Csv (Join-Path $d "${arm}_seed${k}_energy.csv")
    $late = $e | Where-Object { (Get-Num $_.clock) -ge $runLen / 2 }
    if (@($late | Where-Object { (Get-Num $_.code_occupancy) -ge 0.80 }).Count -eq 0 -and @($late).Count -gt 0) { $occOk++ }
    $dt = [double]$s.deaths_exhaust + [double]$s.deaths_errors + [double]$s.deaths_reaper
    $sh = if ($dt -gt 0) { [double]$s.deaths_exhaust / $dt } else { [double]::NaN }
    if ($sh -ge 0.90) { $exhOk++ }
    $out += "  H1 $arm seed ${k}: extinct $($s.extinct), max late occupancy " + ("{0:F3}" -f ((@($late | ForEach-Object { Get-Num $_.code_occupancy }) | Measure-Object -Maximum).Maximum)) + ", exhaustion share " + ("{0:F3}" -f $sh)
  }
  $ok = ($ext -eq 10) -and ($occOk -eq 10) -and ($exhOk -ge 9)
  if (-not $ok) { $h1all = $false }
  $out += "  H1 ${arm}: not extinct $ext/10, occupancy < 0.80 $occOk/10, exhaustion >= 90 % $exhOk/10 -> " + $(if ($ok) { "holds" } else { "fails" })
}
$out += "H1 flux steady state: " + $(if ($h1all) { "PASS" } else { "FAIL" }); $out += ""

# ---- H2 ----
$a = 0; $b = 0
foreach ($k in Seeds) {
  $na = Get-Num ((Read-Csv (Join-Path $d "N-A_seed${k}_samples.csv")) | Select-Object -Last 1).mean_len
  $na3 = Get-Num ((Read-Csv (Join-Path $d "N-A3_seed${k}_samples.csv")) | Select-Object -Last 1).mean_len
  $s1 = Get-Num ((Read-Csv (Join-Path $d1 "armA_seed${k}_samples.csv")) | Select-Object -Last 1).mean_len
  if ($na -gt $s1) { $a++ }; if ($na3 -lt $na) { $b++ }
  $out += "  H2 seed ${k}: N-A $na, stage 1 A $s1, N-A3 $na3"
}
$h2 = ($a -ge 8) -and ($b -ge 8)
$out += "H2 length: N-A longer than stage 1 A $a/10 (>= 8), N-A3 shorter than N-A $b/10 (>= 8): " + $(if ($h2) { "PASS" } else { "FAIL" }); $out += ""

# ---- H3 ----
$mOk = 0; $mList = @()
foreach ($arm in "N-A","N-B","N-C","N-A3") { foreach ($k in Seeds) { $s = Read-Csv (Join-Path $d "${arm}_seed${k}_summary.csv"); $m = Get-Num $s.M; $mList += $m; if ($m -gt 0) { $mOk++ } } }
$out += "H3 M > 0: $mOk/40, M range " + ("{0:F3}" -f ($mList | Measure-Object -Minimum).Minimum) + " to " + ("{0:F3}" -f ($mList | Measure-Object -Maximum).Maximum) + ": " + $(if ($mOk -eq 40) { "PASS" } else { "FAIL" }); $out += ""

# ---- H4 ----
$h4seeds = 0
foreach ($k in Seeds) {
  $rows = @(Read-Csv (Join-Path $d "N-A_seed${k}_switches.csv")); $np = 0; $nh = 0
  for ($i = 0; $i + 1 -lt $rows.Count; $i++) {
    if ($rows[$i].ended_ctx -eq "L" -and $rows[$i + 1].ended_ctx -eq "H") {
      $l = Get-Num $rows[$i].b_frac_all; $h = Get-Num $rows[$i + 1].b_frac_all
      if ([double]::IsNaN($l) -or [double]::IsNaN($h)) { continue }
      $np++; if ($h -gt $l) { $nh++ }
    }
  }
  $share = if ($np -gt 0) { $nh / $np } else { [double]::NaN }
  if ($np -gt 0 -and $share -ge 0.70) { $h4seeds++ }
  $out += "  H4 seed ${k}: pairs $np, higher in H $nh (" + ("{0:F2}" -f $share) + ")"
}
$out += "H4 tracking: $h4seeds/10 seeds with >= 70 % (>= 8): " + $(if ($h4seeds -ge 8) { "PASS" } else { "FAIL" }); $out += ""

# ---- H5 ----
$h5 = 0
foreach ($k in Seeds) { $g = Get-Num ((Read-Csv (Join-Path $d "N-C_seed${k}_samples.csv")) | Select-Object -Last 1).gate_exec_share; if ($g -lt 0.5) { $h5++ }; $out += "  H5 seed ${k}: gate_exec_share $g" }
$out += "H5 gate erodes: $h5/10 below 0.5 (>= 7): " + $(if ($h5 -ge 7) { "PASS" } else { "FAIL" }); $out += ""

# ---- H6 and H7 ----
function Get-MeanOcc($rows) { $v = @($rows | ForEach-Object { Get-Num $_.code_occupancy }); if ($v.Count -eq 0) { [double]::NaN } else { ($v | Measure-Object -Average).Average } }
$h6 = 0; $h7 = 0
foreach ($k in Seeds) {
  $ea = @(Read-Csv (Join-Path $d "N-A_seed${k}_energy.csv")); $eb = @(Read-Csv (Join-Path $d "N-B_seed${k}_energy.csv"))
  $oa = Get-MeanOcc ($ea | Where-Object { (Get-Num $_.clock) -ge $runLen / 2 }); $ob = Get-MeanOcc ($eb | Where-Object { (Get-Num $_.clock) -ge $runLen / 2 })
  if ($ob -lt $oa) { $h6++ }
  $rest = $ea | Select-Object -Skip 10
  $oh = Get-MeanOcc ($rest | Where-Object { $_.ctx -eq "H" }); $ol = Get-MeanOcc ($rest | Where-Object { $_.ctx -eq "L" })
  if ($oh -lt $ol) { $h7++ }
  $out += "  H6/H7 seed ${k}: late occupancy N-A " + ("{0:F4}" -f $oa) + ", N-B " + ("{0:F4}" -f $ob) + "; N-A occupancy in H " + ("{0:F4}" -f $oh) + ", in L " + ("{0:F4}" -f $ol)
}
$out += "H6 the gate costs population: $h6/10 (>= 9): " + $(if ($h6 -ge 9) { "PASS" } else { "FAIL" })
$out += "H7 the context moves the population: $h7/10 (>= 8): " + $(if ($h7 -ge 8) { "PASS" } else { "FAIL" }); $out += ""

# ---- the drive-only null, reported ----
$nl = Read-Csv (Join-Path $d "N-A_null-mu0_seed0_summary.csv"); $nls = (Read-Csv (Join-Path $d "N-A_null-mu0_seed0_samples.csv")) | Select-Object -Last 1
$na0 = (Read-Csv (Join-Path $d "N-A_seed0_samples.csv")) | Select-Object -Last 1
$out += "Drive-only null (N-A, seed 0, mu 0; not scored): final mean length $($nls.mean_len) (N-A seed 0: $($na0.mean_len)), b_frac $($nls.b_frac) ($($na0.b_frac)), N $($nl.N), M $($nl.M), extinct $($nl.extinct)"
$out += ""
$out += "Ledger: max |residual| over all runs = " + ((Get-ChildItem $d -Filter "*_summary.csv" | ForEach-Object { [long](Import-Csv $_.FullName).ledger_max_abs } | Measure-Object -Maximum).Maximum)
$out += "Min store over all runs = " + ((Get-ChildItem $d -Filter "*_summary.csv" | ForEach-Object { [long](Import-Csv $_.FullName).min_store } | Measure-Object -Minimum).Minimum)
$txt = $out -join "`r`n"
[IO.File]::WriteAllText((Join-Path $d "verdicts.txt"), $txt, (New-Object Text.UTF8Encoding($false)))
$txt
