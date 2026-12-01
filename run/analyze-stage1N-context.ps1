# analyze-stage1N-context.ps1 - World OS stage 1N: descriptive (not scored) context gaps, written after scoring to read H7's fail.
# For every run (and the drive-only null): mean occupancy and income per cell in H and in L over energy rows 11 on, and the gaps;
# plus each run's final mean length, b-fraction and median replication times in L and H.
# Usage: powershell -NoProfile -File analyze-stage1N-context.ps1     Output: world-os\results\stage1N\context-gaps.txt
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$d = Join-Path (Split-Path -Parent $here) "results\stage1N"
$inv = [Globalization.CultureInfo]::InvariantCulture
function Get-Num($s) { [double]::Parse($s, $inv) }
function Get-Gap($name) {
  $rows = @(Import-Csv (Join-Path $d "${name}_energy.csv") | Select-Object -Skip 10)
  $h = @($rows | Where-Object { $_.ctx -eq "H" }); $l = @($rows | Where-Object { $_.ctx -eq "L" })
  $oh = ($h | ForEach-Object { Get-Num $_.code_occupancy } | Measure-Object -Average).Average
  $ol = ($l | ForEach-Object { Get-Num $_.code_occupancy } | Measure-Object -Average).Average
  $ih = ($h | ForEach-Object { Get-Num $_.income_per_cell } | Measure-Object -Average).Average
  $il = ($l | ForEach-Object { Get-Num $_.income_per_cell } | Measure-Object -Average).Average
  $last = Import-Csv (Join-Path $d "${name}_samples.csv") | Select-Object -Last 1
  "{0,-20} occ H {1:F4} L {2:F4} gap {3:+0.0000;-0.0000}  income H {4:F3} L {5:F3} gap {6:+0.000;-0.000}  final len {7} b_frac {8} tL {9} tH {10}" -f $name, $oh, $ol, ($oh - $ol), $ih, $il, ($ih - $il), $last.mean_len, $last.b_frac, $last.median_tL, $last.median_tH
}
$out = @("Stage 1N context gaps (descriptive, not scored), " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'"), "")
$out += Get-Gap "N-A_null-mu0_seed0"
foreach ($arm in "N-A","N-B","N-C","N-A3") { foreach ($k in 0..9) { $out += Get-Gap "${arm}_seed${k}" } }
$txt = $out -join "`r`n"
[IO.File]::WriteAllText((Join-Path $d "context-gaps.txt"), $txt, (New-Object Text.UTF8Encoding($false)))
$txt
