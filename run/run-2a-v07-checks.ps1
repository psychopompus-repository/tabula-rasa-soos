# run-2a-v07-checks.ps1 - World OS stage 2a, design v0.7: compile WorldOS2a7.cs and run checks T1a, T1b, T2, T3, T4a-d, T5, T6, T7, T8, T9a, T9b (section 4).
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-2a-v07-checks.ps1" [-Steps 50000] [-Threads 7] [-Smoke]
#   -Smoke: code test only, no check. It compiles v0.3 (WorldOS2a.cs), v0.6 (WorldOS2a6.cs) and v0.7 (WorldOS2a7.cs) together and checks that
#           v0.7's CTRL path on v0.3 streams gives the v0.3 fingerprint (3000 steps, seed 3), that CTRL-FB+ is identical to v0.6 (CTRL unchanged),
#           and that SUM-FB+ and SUM-FB- differ from v0.6 (the law changed); then it times 2000 steps of each arm.
# Output: world-os\results\stage2a-v07\checks.txt (or smoke.txt)
param([int]$Steps = 50000, [int]$Threads = 7, [switch]$Smoke)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\stage2a-v07"
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
$enc = New-Object Text.UTF8Encoding($false)
if ($Smoke) {
    Add-Type -Path @((Join-Path $root "src\WorldOS2a.cs"), (Join-Path $root "src\WorldOS2a6.cs"), (Join-Path $root "src\WorldOS2a7.cs")) -CompilerParameters $cp
    $t0 = Get-Date
    $a = [WorldOS2a]::RunOne(3, 0, 3000, $true, $true, $true, $true)
    $b = [WorldOS2a7]::RunOne(3, 0, 3000, 0, $true, $true)
    $text = "Smoke (code test, not a check): v0.3 fingerprint " + $a.Fingerprint() + ", v0.7 CTRL on v0.3 streams " + $b.Fingerprint() + " -> " + $(if ($a.Fingerprint() -eq $b.Fingerprint()) { "identical" } else { "DIFFERENT" }) + "`r`n"
    $e6 = [WorldOS2a6]::RunArm(3, 0, 3000); $e7 = [WorldOS2a7]::RunArm(3, 0, 3000)
    $text += "  CTRL-FB+ v0.6 " + $e6.Fingerprint() + ", v0.7 " + $e7.Fingerprint() + " -> " + $(if ($e6.Fingerprint() -eq $e7.Fingerprint()) { "identical (expected)" } else { "DIFFERENT (unexpected)" }) + "`r`n"
    $d6 = [WorldOS2a6]::RunArm(3, 1, 3000); $d7 = [WorldOS2a7]::RunArm(3, 1, 3000)
    $text += "  SUM-FB+ v0.6 " + $d6.Fingerprint() + ", v0.7 " + $d7.Fingerprint() + " -> " + $(if ($d6.Fingerprint() -eq $d7.Fingerprint()) { "identical (unexpected)" } else { "different (expected)" }) + "`r`n"
    $c6 = [WorldOS2a6]::RunArm(3, 2, 3000); $c7 = [WorldOS2a7]::RunArm(3, 2, 3000)
    $text += "  SUM-FB- v0.6 " + $c6.Fingerprint() + ", v0.7 " + $c7.Fingerprint() + " -> " + $(if ($c6.Fingerprint() -eq $c7.Fingerprint()) { "identical (unexpected)" } else { "different (expected)" }) + "`r`n"
    $text += "  constants: sigma " + [WorldOS2a7]::Sigma + ", r0 " + ([WorldOS2a7]::R0).ToString("F4", [Globalization.CultureInfo]::InvariantCulture) + ", d*(0.98) " + ([WorldOS2a7]::DStar(0.98)).ToString("F4", [Globalization.CultureInfo]::InvariantCulture) + "`r`n"
    foreach ($arm in 0..3) {
        $t1 = Get-Date; $w = [WorldOS2a7]::RunArm(0, $arm, 2000)
        $text += "  arm " + [WorldOS2a7]::ArmName[$arm] + ": 2000 steps in " + [int]((Get-Date) - $t1).TotalSeconds + " s, concepts " + $w.N + ", families found/held back/tested/made " + $w.FamFound + "/" + $w.FamBlocked + "/" + $w.FamTested + "/" + $w.FamMade + "`r`n"
    }
    $text += "Run at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
    [IO.File]::WriteAllText((Join-Path $out "smoke.txt"), $text, $enc)
    $text
    exit
}
Add-Type -Path (Join-Path $root "src\WorldOS2a7.cs") -CompilerParameters $cp
$t0 = Get-Date
$text = [WorldOS2a7]::Checks($Steps, $Threads)
$text += "`r`nRun at " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", " + [int]((Get-Date) - $t0).TotalSeconds + " s`r`n"
[IO.File]::WriteAllText((Join-Path $out "checks.txt"), $text, $enc)
$text
