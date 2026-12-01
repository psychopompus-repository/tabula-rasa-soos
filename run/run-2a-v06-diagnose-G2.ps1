# run-2a-v06-diagnose-G2.ps1 - diagnosis only (not scoring), run after the v0.6 arms on 2026-11-26.
# G2 failed (>= 6 of 8 pairs bound in 2/10 SUM-FB+ seeds) and partner pairs ended about 0.9 apart instead of d* ~ 0.45.
# Hypothesis under test: consolidation puts o_k and s_k into different nodes early; concepts move only under their active siblings,
# so a split pair never feels its own pull again. This reruns the 10 SUM-FB+ arms (deterministic: the same worlds as the scored runs,
# checked against runs.txt) and, for each pair, reports sibling status over time, the first split (when, by which node, distance then),
# mean distance while siblings and while split, and the end state (distance, d*(tanh S), S, L, bound or not). Nothing is scored.
# -Start (added 2026-11-26 21:03 UTC, after the first output): the same reruns, but it prints, for each pair, its distance when both
# concepts first exist, at step 1000, at step 5000 and at the end, to ask whether the pairs that end far apart simply started far apart.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v06-diagnose-G2.ps1" [-Steps 50000] [-Threads 7] [-Start] [-OutName <file>]
# Output: world-os\results\stage2a-v06\diagnose-G2.txt (default) or diagnose-G2-start.txt (-Start)
param([int]$Steps = 50000, [int]$Threads = 7, [switch]$Start, [string]$OutName = "")
if ($OutName -eq "") { if ($Start) { $OutName = "diagnose-G2-start.txt" } else { $OutName = "diagnose-G2.txt" } }
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v06"
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path @((Join-Path $root "src\WorldOS2a6.cs"), (Join-Path $here "G2Diag.cs")) -CompilerParameters $cp
$t0 = Get-Date
$what = if ($Start) { "G2 diagnosis, starting distances (not scoring)" } else { "G2 diagnosis (not scoring)" }
$text = "${what}: SUM-FB+, seeds 0-9, $Steps steps, rerun deterministically`r`n" + [G2Diag]::Run($Threads, $Steps, (Join-Path $out "runs.txt"), [bool]$Start) +"`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
[IO.File]::WriteAllText((Join-Path $out $OutName), $text, (New-Object Text.UTF8Encoding($false)))
$text
