# run-stage1-unseal.ps1 - World OS stage 1: unseal and score (2026-11-26).
#   1. verifies the sealed outputs against SEAL.txt (refuses if anything changed);
#   2. scores Milo's Claude's P1-P7 (WorldOS.Score) -> verdicts.txt;
#   3. scores Alisha's Q1-Q6 under SCORING-DEFINITIONS_2026-11-26.md (WorldOS.ScoreAlisha) -> verdicts_alisha.txt;
#   4. Q7: reruns arm A seeds 0-9 with the observer counter into q7-rerun\, checks samples/switches byte-for-byte
#      against the sealed files, and reports organisms born faster than the ancestor in both contexts -> q7_rerun.txt.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-stage1-unseal.ps1" [-Units 2000000000] [-Threads 7]
param([long]$Units = 2000000000, [int]$Threads = 7)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$src = Join-Path $root "src\WorldOS.cs"
$out = Join-Path $root "results\stage1"
$enc = New-Object Text.UTF8Encoding($false)
[Environment]::CurrentDirectory = $out
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"
[void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
$cp.GenerateInMemory = $true
Add-Type -Path $src -CompilerParameters $cp

# 1. the seal
$expected = (Get-Content (Join-Path $out "SEAL.txt") -Encoding UTF8 | Select-Object -Skip 2) | Where-Object { $_.Trim().Length -gt 0 }
$files = Get-ChildItem $out -File | Where-Object { $_.Name -like "arm*_seed*" -or $_.Name -eq "runs.txt" } | Sort-Object Name
$now = foreach ($f in $files) { (Get-FileHash $f.FullName -Algorithm SHA256).Hash.ToLower() + "  " + $f.Name }
if ((Compare-Object $expected $now -SyncWindow 0) -ne $null) { throw "Outputs differ from SEAL.txt; refusing to score." }
"Seal verified: $($now.Count) files unchanged since sealing. Unsealed " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'")

# 2-3. scoring
$v = [WorldOS]::Score($out); [IO.File]::WriteAllText((Join-Path $out "verdicts.txt"), $v, $enc); $v
$va = [WorldOS]::ScoreAlisha($out); [IO.File]::WriteAllText((Join-Path $out "verdicts_alisha.txt"), $va, $enc); $va

# 4. Q7 logged rerun
$rr = Join-Path $out "q7-rerun"; New-Item -ItemType Directory -Force $rr | Out-Null
$q7 = [WorldOS]::RerunArmALogged($Units, $rr, $Threads)
$same = 0; $diff = @()
for ($s = 0; $s -lt 10; $s++) {
    foreach ($kind in "samples", "switches") {
        $a = (Get-FileHash (Join-Path $out "armA_seed${s}_$kind.csv") -Algorithm SHA256).Hash
        $b = (Get-FileHash (Join-Path $rr "armA_seed${s}_$kind.csv") -Algorithm SHA256).Hash
        if ($a -eq $b) { $same++ } else { $diff += "armA_seed${s}_$kind.csv" }
    }
}
$check = "Rerun identity check: $same/20 files byte-identical to the sealed runs" + $(if ($diff.Count) { "; DIFFERENT: " + ($diff -join ", ") } else { "" })
$runsWith = 0; foreach ($line in ($q7 -split "`r?`n" | Select-Object -Skip 1)) { if ($line -and [long]($line.Split(',')[2]) -gt 0) { $runsWith++ } }
$verdict = "Q7: organisms born faster than the ancestor in both contexts appear in $runsWith/10 A runs (needs >= 1) " + $(if ($diff.Count -eq 0 -and $runsWith -ge 1) { "PASS" } elseif ($diff.Count) { "VOID (rerun not identical)" } else { "FAIL" })
$q7text = $check + "`r`n" + $verdict + "`r`n`r`n" + $q7
[IO.File]::WriteAllText((Join-Path $out "q7_rerun.txt"), $q7text, $enc)
$q7text
