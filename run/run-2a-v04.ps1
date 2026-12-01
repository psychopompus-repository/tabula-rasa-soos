# run-2a-v04.ps1 - World OS stage 2a, design v0.4: the scored arms (CTRL-FB+, SUM-FB+, SUM-FB-, MAX-FB+; seeds 0-9),
# then the scoring of G1-G4 and Q10 (section 4). Run run-2a-v04-checks.ps1 first; every check must pass before this (section 6).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v04.ps1" [-Steps 50000] [-Threads 7] [-ScoreOnly]
# Output: world-os\results\stage2a-v04\arm<NAME>_seed<k>_{summary,series}.csv, runs.txt, verdicts.txt
param([int]$Steps = 50000, [int]$Threads = 7, [switch]$ScoreOnly)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v04"
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path (Join-Path $root "src\WorldOS2a4.cs") -CompilerParameters $cp
$enc = New-Object Text.UTF8Encoding($false)
if (-not $ScoreOnly) {
    $t0 = (Get-Date).ToUniversalTime()
    $rows = [WorldOS2a4]::RunArms($Steps, $out, $Threads)
    $runs = "Stage 2a v0.4 arms, $Steps steps each, started " + $t0.ToString("yyyy-MM-dd HH:mm 'UTC'") + ", finished " + (Get-Date).ToUniversalTime().ToString("HH:mm 'UTC'") + "`r`n" + $rows
    [IO.File]::WriteAllText((Join-Path $out "runs.txt"), $runs, $enc)
}
$v = [WorldOS2a4]::Score($out)
[IO.File]::WriteAllText((Join-Path $out "verdicts.txt"), $v, $enc)
$v
