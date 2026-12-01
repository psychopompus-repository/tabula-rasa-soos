# run-2a-v08.ps1 - World OS stage 2a, design v0.8: the scored arms (CTRL-FB+, SUM-FB+, SUM-FB-, MAX-FB+; seeds 0-9),
# then the scoring of G1-G8 and Q10 (section 6) with Amendment 1's reading rules. Run run-2a-v08-checks.ps1 first; every check must pass before this (section 8).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v08.ps1" [-Steps 50000] [-Threads 7] [-ScoreOnly] [-SubDir <name>]
#   -SubDir: write into results\stage2a-v08\<name>\ instead (a code test of the arms and the scoring at few steps; never scored)
# Output: world-os\results\stage2a-v08\arm<NAME>_seed<k>_{summary,series,pairs}.csv, runs.txt, verdicts.txt
param([int]$Steps = 50000, [int]$Threads = 7, [switch]$ScoreOnly, [string]$SubDir = "")
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v08"
if ($SubDir -ne "") { $out = Join-Path $out $SubDir }
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path (Join-Path $root "src\WorldOS2a8.cs") -CompilerParameters $cp
$enc = New-Object Text.UTF8Encoding($false)
if (-not $ScoreOnly) {
    $t0 = (Get-Date).ToUniversalTime()
    $rows = [WorldOS2a8]::RunArms($Steps, $out, $Threads)
    $runs = "Stage 2a v0.8 arms, $Steps steps each, started " + $t0.ToString("yyyy-MM-dd HH:mm 'UTC'") + ", finished " + (Get-Date).ToUniversalTime().ToString("HH:mm 'UTC'") + "`r`n" + $rows
    [IO.File]::WriteAllText((Join-Path $out "runs.txt"), $runs, $enc)
}
$v = [WorldOS2a8]::Score($out)
[IO.File]::WriteAllText((Join-Path $out "verdicts.txt"), $v, $enc)
$v
