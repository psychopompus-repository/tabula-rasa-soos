# run-danger-toy.ps1 - "danger without a body", the toy test (design world-os\DANGER-TOY_design_v0.1_2026-11-30.md).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-danger-toy.ps1"      (about a minute)
# Output: world-os\results\danger-toy\verdicts.txt, checks.txt, estimates.csv
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$src = Join-Path $root "src\DangerToy.cs"
$out = Join-Path $root "results\danger-toy"
New-Item -ItemType Directory -Force $out | Out-Null
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"; [void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll"); $cp.GenerateInMemory = $true
Add-Type -Path $src -CompilerParameters $cp
$enc = New-Object Text.UTF8Encoding($false)
$t0 = Get-Date
$est = $null; $chk = $null
$v = [DangerToy]::RunAll([ref]$est, [ref]$chk)
$stamp = "Run at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + " in " + [math]::Round(((Get-Date) - $t0).TotalSeconds, 1) + " s; source SHA-256 " + (Get-FileHash $src -Algorithm SHA256).Hash
[IO.File]::WriteAllText((Join-Path $out "verdicts.txt"), $v + $stamp + "`n", $enc)
[IO.File]::WriteAllText((Join-Path $out "checks.txt"), $chk + $stamp + "`n", $enc)
[IO.File]::WriteAllText((Join-Path $out "estimates.csv"), $est, $enc)
$v; $chk; $stamp
