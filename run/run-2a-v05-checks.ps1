# run-2a-v05-checks.ps1 - World OS stage 2a, design v0.5: compile WorldOS2a5.cs and run checks T1a, T1b, T5, T2, T2-, T3, T4 (section 2).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v05-checks.ps1" [-Steps 50000] [-Threads 7] [-Smoke]
#   -Smoke: code test only, no check and no law change. It compiles v0.3 (WorldOS2a.cs) and v0.5 (WorldOS2a5.cs) together and
#           checks that v0.5's CTRL path on v0.3 streams gives the v0.3 fingerprint (3000 steps, seed 3), that SUM-FB- is identical to
#           v0.4 and SUM-FB+ is not (WorldOS2a4.cs is compiled too), then times 2000 steps of each law.
# Output: world-os\results\stage2a-v05\checks.txt (or smoke.txt)
param([int]$Steps = 50000, [int]$Threads = 7, [switch]$Smoke)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v05"
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
$enc = New-Object Text.UTF8Encoding($false)
if ($Smoke) {
    Add-Type -Path @((Join-Path $root "src\WorldOS2a.cs"), (Join-Path $root "src\WorldOS2a4.cs"), (Join-Path $root "src\WorldOS2a5.cs")) -CompilerParameters $cp
    $t0 = Get-Date
    $a = [WorldOS2a]::RunOne(3, 0, 3000, $true, $true, $true, $true)
    $b = [WorldOS2a5]::RunOne(3, 0, 3000, 0, $true, $true)
    $text = "Smoke (code test, not a check): v0.3 fingerprint " + $a.Fingerprint() + ", v0.5 CTRL on v0.3 streams " + $b.Fingerprint() + " -> " + $(if ($a.Fingerprint() -eq $b.Fingerprint()) { "identical" } else { "DIFFERENT" }) + "`r`n"
    # the one term changed acts only with feedback from above, so SUM-FB- must be unchanged from v0.4, and SUM-FB+ must differ
    $c4 = [WorldOS2a4]::RunArm(3, 2, 3000); $c5 = [WorldOS2a5]::RunArm(3, 2, 3000)
    $text += "  SUM-FB- v0.4 " + $c4.Fingerprint() + ", v0.5 " + $c5.Fingerprint() + " -> " + $(if ($c4.Fingerprint() -eq $c5.Fingerprint()) { "identical (expected)" } else { "DIFFERENT (unexpected)" }) + "`r`n"
    $d4 = [WorldOS2a4]::RunArm(3, 1, 3000); $d5 = [WorldOS2a5]::RunArm(3, 1, 3000)
    $text += "  SUM-FB+ v0.4 " + $d4.Fingerprint() + ", v0.5 " + $d5.Fingerprint() + " -> " + $(if ($d4.Fingerprint() -eq $d5.Fingerprint()) { "identical (unexpected)" } else { "different (expected)" }) + "`r`n"
    foreach ($arm in 0..3) {
        $t1 = Get-Date; $w = [WorldOS2a5]::RunArm(0, $arm, 2000)
        $text += "  arm " + [WorldOS2a5]::ArmName[$arm] + ": 2000 steps in " + [int]((Get-Date) - $t1).TotalSeconds + " s, concepts " + $w.N + "`r`n"
    }
    $text += "Run at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
    [IO.File]::WriteAllText((Join-Path $out "smoke.txt"), $text, $enc)
    $text
    exit
}
Add-Type -Path (Join-Path $root "src\WorldOS2a5.cs") -CompilerParameters $cp
$t0 = Get-Date
$text = [WorldOS2a5]::Checks($Steps, $Threads)
$text += "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
[IO.File]::WriteAllText((Join-Path $out "checks.txt"), $text, $enc)
$text
