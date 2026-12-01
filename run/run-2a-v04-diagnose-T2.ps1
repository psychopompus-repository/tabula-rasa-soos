# run-2a-v04-diagnose-T2.ps1 - diagnosis only (no check, no scoring, no law change), run after T2 failed on 2026-11-26.
# It repeats T2's freeze test (seed 0, 5000 steps, then a fixed scene with the focus frozen, 200 steps) for several laws, with feedback from above on and off,
# to see which part of the error stays when nothing changes.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v04-diagnose-T2.ps1"
# Output: world-os\results\stage2a-v04\diagnose-T2.txt
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v04"
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path (Join-Path $root "src\WorldOS2a4.cs") -CompilerParameters $cp
$text = "T2 diagnosis (not a check): mean E over the 50 steps before freezing, and over steps 150-200 after; active concepts (a > 0.05) at the end`r`n"
foreach ($c in @(@(0, $true, $true, "CTRL FB+ (v0.3 streams, as v0.3's T2)"), @(0, $true, $false, "CTRL FB+ (v0.4 streams)"), @(1, $true, $false, "SUM FB+"), @(1, $false, $false, "SUM FB-"), @(2, $true, $false, "MAX FB+"))) {
    $w = [WorldOS2a4]::RunOne(0, 1, 5000, $c[0], $c[1], $c[2])
    $n = $w.ETrace.Count; $before = 0; for ($k = $n - 50; $k -lt $n; $k++) { $before += $w.ETrace[$k] / 50 }
    $w.FixedScene = $true; $w.FreezeFocus = $true
    for ($t = 0; $t -lt 200; $t++) { $w.Step() }
    $after = 0; for ($k = $n + 150; $k -lt $n + 200; $k++) { $after += $w.ETrace[$k] / 50 }
    $act = 0; $sat = 0; for ($i = 0; $i -lt $w.N; $i++) { if ($w.Alive[$i] -and $w.A[$i] -gt 0.05) { $act++; if ($w.A[$i] -gt 0.95) { $sat++ } } }
    $text += ("  {0,-40} before {1:E3}  after {2:E3}  ratio {3,7:F2} %  active {4} (of which a > 0.95: {5}), concepts {6}`r`n" -f $c[3], $before, $after, (100 * $after / $before), $act, $sat, $w.N)
}
$text += "Run at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + "`r`n"
[IO.File]::WriteAllText((Join-Path $out "diagnose-T2.txt"), $text, (New-Object Text.UTF8Encoding($false)))
$text
