# run-2a-v07.ps1 - World OS stage 2a, design v0.7: the scored arms (CTRL-FB+, SUM-FB+, SUM-FB-, MAX-FB+; seeds 0-9),
# then the scoring of G1-G7 and Q10 (section 6). Run run-2a-v07-checks.ps1 first; every check must pass before this (section 8).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v07.ps1" [-Steps 50000] [-Threads 7] [-ScoreOnly]
# Output: world-os\results\stage2a-v07\arm<NAME>_seed<k>_{summary,series,pairs}.csv, runs.txt, verdicts.txt
param([int]$Steps = 50000, [int]$Threads = 7, [switch]$ScoreOnly)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v07"
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path (Join-Path $root "src\WorldOS2a7.cs") -CompilerParameters $cp
$enc = New-Object Text.UTF8Encoding($false)
if (-not $ScoreOnly) {
    $t0 = (Get-Date).ToUniversalTime()
    $rows = [WorldOS2a7]::RunArms($Steps, $out, $Threads)
    $runs = "Stage 2a v0.7 arms, $Steps steps each, started " + $t0.ToString("yyyy-MM-dd HH:mm 'UTC'") + ", finished " + (Get-Date).ToUniversalTime().ToString("HH:mm 'UTC'") + "`r`n" + $rows
    [IO.File]::WriteAllText((Join-Path $out "runs.txt"), $runs, $enc)
}
$v = [WorldOS2a7]::Score($out)
[IO.File]::WriteAllText((Join-Path $out "verdicts.txt"), $v, $enc)
$v
