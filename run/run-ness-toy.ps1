# run-ness-toy.ps1 - World OS NESS base layer: compile NessToy.cs and run the toy checks TN1-TN6
# (design NESS-base-layer_design_v0.1 section 7b, registered 2026-11-28 04:05 UTC). Known answers only.
# Usage (from any folder):  powershell -NoProfile -File "<project>\world-os\run\run-ness-toy.ps1" [-Seed 1]
# Output: world-os\results\ness-toy\toy-checks_seed<seed>.txt (and the same text on screen).
param([int]$Seed = 1)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$src = Join-Path $root "src\NessToy.cs"
$out = Join-Path $root "results\ness-toy"
New-Item -ItemType Directory -Force $out | Out-Null

if (-not ("NessToy" -as [type])) {
    $cp = New-Object System.CodeDom.Compiler.CompilerParameters
    $cp.CompilerOptions = "/optimize+"
    [void]$cp.ReferencedAssemblies.Add("System.dll")
    [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
    $cp.GenerateInMemory = $true
    Add-Type -Path $src -CompilerParameters $cp
}
$sw = [Diagnostics.Stopwatch]::StartNew()
$text = [NessToy]::RunAll($Seed)
$sw.Stop()
$text += "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [math]::Round($sw.Elapsed.TotalSeconds,1) + " s`r`n"
$text += "Source SHA-256: " + (Get-FileHash $src -Algorithm SHA256).Hash + "`r`n"
[IO.File]::WriteAllText((Join-Path $out ("toy-checks_seed" + $Seed + ".txt")), $text, (New-Object Text.UTF8Encoding($false)))
$text
