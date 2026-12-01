# run-2a-v04-checks.ps1 - World OS stage 2a, design v0.4: compile WorldOS2a4.cs and run checks T1a, T1b, T5, T2, T3, T4 (section 2).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v04-checks.ps1" [-Steps 50000] [-Threads 7] [-Smoke]
#   -Smoke: code test only, no check and no law change. It compiles v0.3 (WorldOS2a.cs) and v0.4 (WorldOS2a4.cs) together and
#           checks that v0.4's CTRL path on v0.3 streams gives the v0.3 fingerprint (3000 steps, seed 3), then times 2000 steps of each v0.4 law.
# Output: world-os\results\stage2a-v04\checks.txt (or smoke.txt)
param([int]$Steps = 50000, [int]$Threads = 7, [switch]$Smoke)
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
$enc = New-Object Text.UTF8Encoding($false)
if ($Smoke) {
    Add-Type -Path @((Join-Path $root "src\WorldOS2a.cs"), (Join-Path $root "src\WorldOS2a4.cs")) -CompilerParameters $cp
    $t0 = Get-Date
    $a = [WorldOS2a]::RunOne(3, 0, 3000, $true, $true, $true, $true)
    $b = [WorldOS2a4]::RunOne(3, 0, 3000, 0, $true, $true)
    $text = "Smoke (code test, not a check): v0.3 fingerprint " + $a.Fingerprint() + ", v0.4 CTRL on v0.3 streams " + $b.Fingerprint() + " -> " + $(if ($a.Fingerprint() -eq $b.Fingerprint()) { "identical" } else { "DIFFERENT" }) + "`r`n"
    foreach ($arm in 0..3) {
        $t1 = Get-Date; $w = [WorldOS2a4]::RunArm(0, $arm, 2000)
        $text += "  arm " + [WorldOS2a4]::ArmName[$arm] + ": 2000 steps in " + [int]((Get-Date) - $t1).TotalSeconds + " s, concepts " + $w.N + "`r`n"
    }
    $text += "Run at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
    [IO.File]::WriteAllText((Join-Path $out "smoke.txt"), $text, $enc)
    $text
    exit
}
Add-Type -Path (Join-Path $root "src\WorldOS2a4.cs") -CompilerParameters $cp
$t0 = Get-Date
$text = [WorldOS2a4]::Checks($Steps, $Threads)
$text += "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
[IO.File]::WriteAllText((Join-Path $out "checks.txt"), $text, $enc)
$text
