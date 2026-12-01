# run-2a-v08-sweep.ps1 - World OS stage 2a, design v0.8, Amendment 1 item 10.2: the sensitivity sweep, run AFTER the scored arms.
# Not scoring and not gating. SUM-FB+, seeds 0-9, 50000 steps, one constant at a time around the scored point (alpha_L 0.0001,
# threshold 0.5, lambda 0.02): alpha_L in {0.001, 0.0003, 0.00003}, threshold in {0, 0.25, 1.0}, lambda in {0.01, 0.05}; 80 runs.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v08-sweep.ps1" [-Steps 50000] [-Threads 7] [-OutName <file>]
# Output: world-os\results\stage2a-v08\sweep.txt
param([int]$Steps = 50000, [int]$Threads = 7, [string]$OutName = "sweep.txt")
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v08"
New-Item -ItemType Directory -Force $out | Out-Null
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path (Join-Path $root "src\WorldOS2a8.cs") -CompilerParameters $cp
$t0 = Get-Date
$text = "Stage 2a v0.8 sensitivity sweep (Amendment 1, 10.2; not scoring): SUM-FB+, seeds 0-9, $Steps steps`r`n" + [WorldOS2a8]::Sweep($Steps, $Threads) + "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
[IO.File]::WriteAllText((Join-Path $out $OutName), $text, (New-Object Text.UTF8Encoding($false)))
$text
