# run-2a.ps1 - World OS stage 2a: the scored arms (FB+ and FB-, seeds 0-9), then the scoring of F1-F4 and Q10.
# Run run-2a-checks.ps1 first; T1-T4 must pass before any scored run (design v0.3 section 9).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a.ps1" [-Steps 50000] [-Threads 7] [-ScoreOnly]
# Output: world-os\results\stage2a\arm{FBplus,FBminus}_seed<k>_{summary,series}.csv, runs.txt, verdicts.txt
param([int]$Steps = 50000, [int]$Threads = 7, [switch]$ScoreOnly)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a"
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path (Join-Path $root "src\WorldOS2a.cs") -CompilerParameters $cp
$enc = New-Object Text.UTF8Encoding($false)
if (-not $ScoreOnly) {
    $t0 = (Get-Date).ToUniversalTime()
    $rows = [WorldOS2a]::RunArms($Steps, $out, $Threads)
    $runs = "Stage 2a arms, $Steps steps each, started " + $t0.ToString("yyyy-MM-dd HH:mm 'UTC'") + ", finished " + (Get-Date).ToUniversalTime().ToString("HH:mm 'UTC'") + "`r`n" + $rows
    [IO.File]::WriteAllText((Join-Path $out "runs.txt"), $runs, $enc)
}
$v = [WorldOS2a]::Score($out)
[IO.File]::WriteAllText((Join-Path $out "verdicts.txt"), $v, $enc)
$v
