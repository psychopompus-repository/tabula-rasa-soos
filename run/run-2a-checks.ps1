# run-2a-checks.ps1 - World OS stage 2a: compile WorldOS2a.cs and run checks T1-T4 (design v0.3 section 5, Amendment 1).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-checks.ps1" [-Steps 50000] [-Threads 7]
# Output: world-os\results\stage2a\checks.txt
param([int]$Steps = 50000, [int]$Threads = 7)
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
$t0 = Get-Date
$text = [WorldOS2a]::Checks($Steps, $Threads)
$text += "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
[IO.File]::WriteAllText((Join-Path $out "checks.txt"), $text, (New-Object Text.UTF8Encoding($false)))
$text
