# run-sanity.ps1 - World OS stages 0-1: compile WorldOS.cs, run sanity checks S1-S3 and a speed test.
# Usage (from any folder):  powershell -NoProfile -File "<project>\world-os\run\run-sanity.ps1" [-SpeedUnits 100000000]
# Output: world-os\results\stage1\sanity.txt (and the same text on screen).
param([long]$SpeedUnits = 100000000)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$src = Join-Path $root "src\WorldOS.cs"
$out = Join-Path $root "results\stage1"
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out

if (-not ("WorldOS" -as [type])) {
    $cp = New-Object System.CodeDom.Compiler.CompilerParameters
    $cp.CompilerOptions = "/optimize+"
    [void]$cp.ReferencedAssemblies.Add("System.dll")
    [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
    $cp.GenerateInMemory = $true
    Add-Type -Path $src -CompilerParameters $cp
}

$text = [WorldOS]::Sanity()
$text += "`r`nSpeed test ($SpeedUnits world time units per arm, seed 9):`r`n" + [WorldOS]::Speed($SpeedUnits)
$text += "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + "`r`n"
[IO.File]::WriteAllText((Join-Path $out "sanity.txt"), $text, (New-Object Text.UTF8Encoding($false)))
$text
