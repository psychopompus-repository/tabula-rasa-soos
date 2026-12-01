# run-stage1N-checks.ps1 - World OS stage 1N: compile WorldOS1N.cs, run the checks N-S1 to N-S5 (design v0.2 section 6)
# and the 1 % plumbing test (not scored; it also gives the run time of a scored run).
# Usage (from any folder):  powershell -NoProfile -File "<project>\world-os\run\run-stage1N-checks.ps1" [-Fraction 0.01]
# Output: world-os\results\stage1N\checks.txt and plumbing.txt (and the same text on screen).
param([double]$Fraction = 0.01)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$src = Join-Path $root "src\WorldOS1N.cs"
$out = Join-Path $root "results\stage1N"
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out
if (-not ("WorldOS1N" -as [type])) {
    $cp = New-Object System.CodeDom.Compiler.CompilerParameters
    $cp.CompilerOptions = "/optimize+"
    [void]$cp.ReferencedAssemblies.Add("System.dll")
    [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
    $cp.GenerateInMemory = $true
    Add-Type -Path $src -CompilerParameters $cp
}
$enc = New-Object Text.UTF8Encoding($false)
$stamp = { "Run at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + "; source SHA-256 " + (Get-FileHash $src -Algorithm SHA256).Hash }
$c = [WorldOS1N]::Checks1N() + "`r`n" + (& $stamp) + "`r`n"
[IO.File]::WriteAllText((Join-Path $out "checks.txt"), $c, $enc)
$c
$p = [WorldOS1N]::Plumbing1N($Fraction) + "`r`n" + (& $stamp) + "`r`n"
[IO.File]::WriteAllText((Join-Path $out "plumbing.txt"), $p, $enc)
$p
