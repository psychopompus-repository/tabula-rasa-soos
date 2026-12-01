# run-2a-v07-diagnose-T5.ps1 - diagnosis only (not scoring), run after the v0.7 checks on 2026-11-27 (T5 failed: 8/10, needing 9).
# T5 counts a pair or an object pair as failing when one of its concepts is missing, and T1b showed only 24-28 of the 28 pattern concepts alive.
# This reruns T1b's 10 SUM-FB+ worlds (deterministic: the same worlds as the check; T5's counts are printed to compare with checks.txt) and
# reports, per seed, the sources with no live concept at the end, the deletions by source, S for each existing partner pair, and any object
# pair with S >= 0. Nothing is scored or changed.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v07-diagnose-T5.ps1" [-Steps 50000] [-Threads 7]
# Output: world-os\results\stage2a-v07\diagnose-T5.txt
param([int]$Steps = 50000, [int]$Threads = 7, [string]$OutName = "diagnose-T5.txt")
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v07"
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path @((Join-Path $root "src\WorldOS2a7.cs"), (Join-Path $here "T5Diag.cs")) -CompilerParameters $cp
$t0 = Get-Date
$text = "T5 diagnosis (not scoring): T1b's SUM-FB+ worlds, seeds 100-109, $Steps steps, rerun deterministically`r`n" + [T5Diag]::Run($Threads, $Steps) + "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
[IO.File]::WriteAllText((Join-Path $out $OutName), $text, (New-Object Text.UTF8Encoding($false)))
$text
