# run-2a-v07-diagnose-binding.ps1 - diagnosis only (not scoring), run after the v0.7 arms on 2026-11-27 (G2 0/10 while G6 passed 8/10).
# It reruns the 10 SUM-FB+ arms (deterministic: the same worlds as the scored runs, checked against runs.txt on 11 columns) and reports
# (A) d at the continuation test for partner-pair families and for the others, (B) what held partner-pair components back under closure,
# (C) each pair's phase locking from step 5000 against its frequency mismatch and the coupling it gets. Nothing is scored.
# It uses two observer-only hooks added to src\WorldOS2a7.cs after the runs (null in every run); the as-run file is kept as
# results\stage2a-v07\WorldOS2a7_as-run.cs.txt (SHA-256 ec12aaef...ad92e).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v07-diagnose-binding.ps1" [-Steps 50000] [-Threads 7] [-OutName <file>]
# Output: world-os\results\stage2a-v07\diagnose-binding.txt
param([int]$Steps = 50000, [int]$Threads = 7, [string]$OutName = "diagnose-binding.txt")
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v07"
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path @((Join-Path $root "src\WorldOS2a7.cs"), (Join-Path $here "BindDiag.cs")) -CompilerParameters $cp
$t0 = Get-Date
$text = "Binding diagnosis (not scoring): SUM-FB+, seeds 0-9, $Steps steps, rerun deterministically`r`n" + [BindDiag]::Run($Threads, $Steps, (Join-Path $out "runs.txt")) + "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
[IO.File]::WriteAllText((Join-Path $out $OutName), $text, (New-Object Text.UTF8Encoding($false)))
$text
