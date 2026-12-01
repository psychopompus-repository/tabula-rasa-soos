# run-2a-v05-q10-ties.ps1 - diagnosis only (not scoring), run after the v0.5 arms on 2026-11-26.
# It reruns the 10 SUM-FB+ arms (deterministic, so the same worlds as the scored runs) and, for the metaphor measure, counts how many of the
# 24 maps tie at the minimum of d(A->B) and d(A->C), and prints the W matrices. The tie rule (Amendment 1: the first map in lexicographic
# order, which is the identity 0123, a dihedral map) decides the "best map" whenever there is a tie.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v05-q10-ties.ps1" [-Threads 7]
# Output: world-os\results\stage2a-v05\q10-ties.txt
param([int]$Threads = 7)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v05"
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path @((Join-Path $root "src\WorldOS2a5.cs"), (Join-Path $here "Q10Ties.cs")) -CompilerParameters $cp
$t0 = Get-Date
$text = "Q10 tie diagnosis (not scoring): SUM-FB+, seeds 0-9, 50000 steps, rerun deterministically`r`n" + [Q10Ties]::Run($Threads) + "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
[IO.File]::WriteAllText((Join-Path $out "q10-ties.txt"), $text, (New-Object Text.UTF8Encoding($false)))
$text
