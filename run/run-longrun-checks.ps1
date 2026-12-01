# run-longrun-checks.ps1 - World OS stage 1N-L: the checks C1-C5 of world-os\NESS-longrun_design_v0.1_2026-11-28.md section 6,
# plus the 1N-L self-test reference for the Linux payload. Written 2026-11-28.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-longrun-checks.ps1" [-SkipC2]
#   About 25-35 minutes on a 4-core machine (C2 alone runs 7 worlds for one stage 1N run length). Start it detached.
# Needs: a .NET 10 runtime (dotnet.exe) for the payload's world.dll; PowerShell 5.1 (.NET Framework) for the Add-Type parts.
# Output: world-os\results\longrun-checks_2026-11-28\checks.txt (and the test folders next to it), DONE.txt at the end.
param([switch]$SkipC2)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $root "results\longrun-checks_2026-11-28"
$src1N = Join-Path $root "src\WorldOS1N.cs"; $srcLong = Join-Path $root "src\WorldOS1NLong.cs"
$payload = Join-Path $root "linux\build\world-os-payload"
$dll = Join-Path $payload "bin\world.dll"
$dotnet = "C:\Program Files\dotnet\dotnet.exe"
$enc = New-Object Text.UTF8Encoding($false)
New-Item -ItemType Directory -Force $out | Out-Null
$reportPath = Join-Path $out "checks.txt"
$script:lines = @()
$script:nPass = 0; $script:nFail = 0
function Add-Line([string]$s) { $script:lines += $s; Write-Host $s; [IO.File]::WriteAllText($reportPath, (($script:lines -join "`r`n") + "`r`n"), $enc) }
function Add-Verdict([string]$label, [bool]$ok, [string]$detail) {
  if ($ok) { $script:nPass++ } else { $script:nFail++ }
  Add-Line ("  " + $label + ": " + $detail + " -> " + $(if ($ok) { "PASS" } else { "FAIL" }))
}
function Get-Norm([string]$path, [bool]$dropLast) {
  $t = [IO.File]::ReadAllText($path).Replace("`r`n", "`n")
  if (-not $dropLast) { return $t }
  ($t.Split("`n") | ForEach-Object { $k = $_.LastIndexOf(","); if ($k -lt 0) { $_ } else { $_.Substring(0, $k) } }) -join "`n"
}
function Get-CsvNames { $l = @(); foreach ($w in "L-NA-s0","L-NA-s1","L-NA-s2","L-NA3-s0","L-NA3-s1","L-null-s0","L-null-s1") { foreach ($k in "samples","energy","switches") { $l += "${w}_${k}.csv" } }; $l += "epochs.csv"; $l }
function Compare-Runs([string]$a, [string]$b) {
  $same = 0; $diff = @()
  foreach ($n in Get-CsvNames) {
    $pa = Join-Path $a $n; $pb = Join-Path $b $n
    if (-not (Test-Path $pa) -or -not (Test-Path $pb)) { $diff += "missing $n"; continue }
    if ((Get-Norm $pa ($n -eq "epochs.csv")) -eq (Get-Norm $pb ($n -eq "epochs.csv"))) { $same++ } else { $diff += "different $n" }
  }
  @{ Same = $same; Total = (Get-CsvNames).Count; Diff = $diff }
}
function Invoke-World([string[]]$argList) { & $dotnet $dll @argList | Out-Null; $LASTEXITCODE }
function Reset-Dir([string]$p) { if (Test-Path $p) { Remove-Item -Recurse -Force $p }; New-Item -ItemType Directory -Force $p | Out-Null; $p }

Add-Line ("World OS 1N-L checks (design NESS-longrun_design_v0.1 section 6), started " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'"))
Add-Line ("Sources: WorldOS1N.cs SHA-256 " + (Get-FileHash $src1N).Hash + ", WorldOS1NLong.cs SHA-256 " + (Get-FileHash $srcLong).Hash)

# ---- 0. build the payload (its world.dll is the .NET 10 build used below) ----
& powershell -NoProfile -File (Join-Path $root "linux\build-payload.ps1") | Out-Null
if ($LASTEXITCODE -ne 0) { throw "build-payload.ps1 failed" }
Add-Line "Payload built (first build: the 1N-L reference is not in it yet)."

# ---- .NET Framework parts (PowerShell Add-Type) ----
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.CompilerOptions = "/optimize+"; [void]$cp.ReferencedAssemblies.Add("System.dll"); [void]$cp.ReferencedAssemblies.Add("System.Core.dll"); $cp.GenerateInMemory = $true
Add-Type -Path @($src1N, $srcLong) -CompilerParameters $cp
[Environment]::CurrentDirectory = $out
Add-Line ("Runtime A: .NET Framework " + [Environment]::Version + " (PowerShell Add-Type); random layout " + [WorldOS1N]::RandomLayout())

Add-Line "C5, stage 1N unchanged (the 1N checks on the edited source, against results\stage1N\checks_run2.txt):"
$c5 = [WorldOS1N]::Checks1N().Replace("`r`n", "`n").TrimEnd()
$ref5 = [IO.File]::ReadAllText((Join-Path $root "results\stage1N\checks_run2.txt")).Replace("`r`n", "`n")
$ref5 = $ref5.Substring(0, $ref5.IndexOf("Totals:")) + "Totals: 5 pass, 0 fail."
Add-Verdict "C5" (($c5 -eq $ref5) -and $c5.Contains("Totals: 5 pass, 0 fail.")) "identical text to the 05:05 UTC run: $($c5 -eq $ref5)"

Add-Line "C1 under .NET Framework (checkpoint at T = 3e7, restore, run on to 2T, against straight to 2T):"
foreach ($c in @(@(0,2,0,0.002), @(0,3,1,0.002), @(0,2,1,0.0), @(1,2,3,0.002), @(2,2,4,0.002))) {
  $r = [WorldOS1N]::CheckpointEquivalence($c[0], $c[1], $c[2], $c[3], 30000000L)
  Add-Verdict "C1-Framework" $r.EndsWith("PASS") $r
}

Add-Line "Cross-runtime, part 1: the self-test configuration (7 worlds, 2 epochs of 2.5e7) under .NET Framework:"
$dirF = Reset-Dir (Join-Path $out "selftest1n-framework")
$o = New-Object WorldOS1N+LongOptions; $o.EpochLength = 25000000L; $o.MaxEpochs = 2; $o.Horizons = [long[]]@()
$rcF = [WorldOS1N]::LongRun($dirF, 7, $o)
Add-Line "  .NET Framework long run exit code $rcF"

# ---- .NET 10 parts (the payload's world.dll) ----
Add-Line ("Runtime B: " + (& $dotnet $dll platform))
$dEq = Reset-Dir (Join-Path $out "equiv-net10")
$rcEq = Invoke-World @("equiv", $dEq)
Add-Line "C1 under .NET 10:"
foreach ($l in (Get-Content (Join-Path $dEq "equiv.txt") | Where-Object { $_ -like "C1 *" })) { Add-Verdict "C1-NET10" $l.EndsWith("PASS") $l }
Add-Line ("  " + (Get-Content (Join-Path $dEq "equiv.txt") | Where-Object { $_ -like "Random layout*" }))

$dRef = Reset-Dir (Join-Path $out "selftest1n-reference")
$rcRef = Invoke-World @("longtest", $dRef, "7", "25000000", "2", "none")
Add-Line "1N-L self-test reference made under .NET 10 (longtest 2 x 2.5e7, exit $rcRef): $dRef"
$x = Compare-Runs $dirF $dRef
Add-Verdict "Cross-runtime (.NET Framework vs .NET 10, all 22 files)" ($x.Same -eq $x.Total -and $rcF -eq 0) ("$($x.Same) of $($x.Total) identical " + ($x.Diff -join "; "))
$dSt = Reset-Dir (Join-Path $out "selftest1n-run")
$rcSt = Invoke-World @("selftest1n", $dSt, $dRef)
Add-Verdict "selftest1n against the reference, new process (.NET 10)" ($rcSt -eq 0) ((Get-Content (Join-Path $dSt "selftest1n.txt") | Where-Object { $_ -like "Long-run*" -or $_ -like "RESULT*" }) -join " ")

# ---- C3: the pause works ----
Add-Line "C3, the automatic pause (negative controls, test command only):"
$dT3ref = Reset-Dir (Join-Path $out "c3-reference"); $rc0 = Invoke-World @("longtest", $dT3ref, "7", "10000000", "3", "none")
$dT1 = Reset-Dir (Join-Path $out "c3-t1")
$rc1 = Invoke-World @("longtest", $dT1, "7", "10000000", "3", "t1")
$p1 = if (Test-Path (Join-Path $dT1 "PAUSED.txt")) { Get-Content (Join-Path $dT1 "PAUSED.txt") -Raw } else { "" }
Add-Verdict "C3 T1 (checkpoint byte flipped after epoch 1)" ($rc1 -eq 10 -and $p1.Contains("T1 integrity") -and (Test-Path (Join-Path $dT1 "checkpoint.bad-E1.bin"))) "exit $rc1, PAUSED.txt names T1: $($p1.Contains('T1 integrity')), bad checkpoint kept: $(Test-Path (Join-Path $dT1 'checkpoint.bad-E1.bin'))"
$rc1b = Invoke-World @("longtest", $dT1, "7", "10000000", "3", "none")
$refused = (Get-Content (Join-Path $dT1 "progress.txt") -Raw).Contains("Not started")
Add-Verdict "C3 refusal (restart without REVIEWED.txt)" ($rc1b -eq 10 -and $refused) "exit $rc1b, refused: $refused"
[IO.File]::WriteAllText((Join-Path $dT1 "REVIEWED.txt"), "Test review (check C3): resume.`n", $enc)
$rc1c = Invoke-World @("longtest", $dT1, "7", "10000000", "3", "none")
$x = Compare-Runs $dT3ref $dT1
Add-Verdict "C3 resume after review (from the previous checkpoint) equals an uninterrupted run" ($rc1c -eq 0 -and $x.Same -eq $x.Total -and -not (Test-Path (Join-Path $dT1 "PAUSED.txt"))) "exit $rc1c, $($x.Same) of $($x.Total) files identical $($x.Diff -join '; '), paused/reviewed notes kept: $(@(Get-ChildItem $dT1 -Filter 'paused_*').Count)/$(@(Get-ChildItem $dT1 -Filter 'reviewed_*').Count)"
$dT2 = Reset-Dir (Join-Path $out "c3-t2")
$rc2 = Invoke-World @("longtest", $dT2, "7", "10000000", "3", "t2")
$p2 = Get-Content (Join-Path $dT2 "PAUSED.txt") -Raw
Add-Verdict "C3 T2 (disk threshold set above any disk)" ($rc2 -eq 10 -and $p2.Contains("T2 disk")) "exit $rc2, PAUSED.txt names T2: $($p2.Contains('T2 disk'))"
$dT3 = Reset-Dir (Join-Path $out "c3-t3")
$rc3 = Invoke-World @("longtest", $dT3, "7", "10000000", "5", "t3")
$p3 = Get-Content (Join-Path $dT3 "PAUSED.txt") -Raw
$ep3 = @(Import-Csv (Join-Path $dT3 "epochs.csv")).Count / 7
Add-Verdict "C3 T3 (thresholds 0, 2 epochs in a row)" ($rc3 -eq 10 -and $p3.Contains("T3 unexpected maintenance") -and $ep3 -eq 2) "exit $rc3, PAUSED.txt names T3: $($p3.Contains('T3 unexpected')), paused after epoch $ep3"

# ---- C4: crash and resume ----
Add-Line "C4, crash and resume (kill the process mid-epoch, start it again):"
$dK0 = Reset-Dir (Join-Path $out "c4-reference"); $rcK0 = Invoke-World @("longtest", $dK0, "7", "20000000", "6", "none")
$dK = Reset-Dir (Join-Path $out "c4-killed")
$proc = Start-Process -FilePath $dotnet -ArgumentList @("`"$dll`"", "longtest", "`"$dK`"", "7", "20000000", "6", "none") -PassThru -WindowStyle Hidden
$t0 = Get-Date
while (-not ((Test-Path (Join-Path $dK "progress.txt")) -and (Get-Content (Join-Path $dK "progress.txt") -Raw).Contains("epoch 2 done"))) {
  if ($proc.HasExited) { break }; if (((Get-Date) - $t0).TotalMinutes -gt 20) { break }; Start-Sleep -Milliseconds 500 }
Start-Sleep -Seconds 6
$killedMid = -not $proc.HasExited
if ($killedMid) { Stop-Process -Id $proc.Id -Force; Start-Sleep -Seconds 2 }
$doneBefore = ([regex]::Matches((Get-Content (Join-Path $dK "progress.txt") -Raw), "epoch \d+ done")).Count
$rcK = Invoke-World @("longtest", $dK, "7", "20000000", "6", "none")
$resumed = (Get-Content (Join-Path $dK "progress.txt") -Raw) -match "resumed from checkpoint.bin at epoch (\d+)"
$x = Compare-Runs $dK0 $dK
Add-Verdict "C4" ($killedMid -and $resumed -and $rcK -eq 0 -and $x.Same -eq $x.Total) "killed mid-run: $killedMid after $doneBefore epochs; resumed: $resumed $(if ($resumed) { 'at epoch ' + $Matches[1] }); exit $rcK; $($x.Same) of $($x.Total) files identical to the uninterrupted run $($x.Diff -join '; ')"

# ---- C2: regression against the scored stage 1N runs ----
if (-not $SkipC2) {
  Add-Line "C2, regression: the first epoch (888 890 497 units, .NET 10) against the scored stage 1N files (.NET Framework), rows with clock < 888 890 497:"
  $dC2 = Reset-Dir (Join-Path $out "c2-epoch1")
  $t2 = Get-Date
  $rcC2 = Invoke-World @("longtest", $dC2, "7", "888890497", "1", "none")
  Add-Line ("  one epoch of 7 worlds: exit $rcC2, " + [math]::Round(((Get-Date) - $t2).TotalMinutes, 1) + " min")
  $map = @{ "L-NA-s0" = "N-A_seed0"; "L-NA-s1" = "N-A_seed1"; "L-NA-s2" = "N-A_seed2"; "L-NA3-s0" = "N-A3_seed0"; "L-NA3-s1" = "N-A3_seed1"; "L-null-s0" = "N-A_null-mu0_seed0" }
  foreach ($w in "L-NA-s0","L-NA-s1","L-NA-s2","L-NA3-s0","L-NA3-s1","L-null-s0") {
    $okAll = $true; $parts = @()
    foreach ($k in "samples","energy","switches") {
      $fa = Get-Norm (Join-Path $dC2 "${w}_${k}.csv") $false; $fb = Get-Norm (Join-Path $root ("results\stage1N\" + $map[$w] + "_${k}.csv")) $false
      $la = @($fa.Split("`n") | Where-Object { $_ -ne "" }); $lb = @($fb.Split("`n") | Where-Object { $_ -ne "" })
      $ka = @($la[0]) + @($la | Select-Object -Skip 1 | Where-Object { [long]($_.Split(",")[0]) -lt 888890497 })
      $kb = @($lb[0]) + @($lb | Select-Object -Skip 1 | Where-Object { [long]($_.Split(",")[0]) -lt 888890497 })
      $eq = ($ka -join "`n") -eq ($kb -join "`n"); if (-not $eq) { $okAll = $false }
      $nd = 0; for ($i = 0; $i -lt [math]::Min($ka.Count, $kb.Count); $i++) { if ($ka[$i] -ne $kb[$i]) { $nd++ } }
      # (wording fixed 2026-11-28 07:15 UTC: the first run printed "88/88 rows DIFFERENT" when one row differed)
      $parts += "$k $($ka.Count - 1)/$($kb.Count - 1) rows, $(if ($eq) { 'all identical' } else { "$nd row(s) differ" })"
    }
    Add-Verdict "C2 $w vs $($map[$w])" $okAll ($parts -join ", ")
  }
} else { Add-Line "C2 skipped (-SkipC2)." }

# ---- the payload, with the reference, and its own self-tests ----
& powershell -NoProfile -File (Join-Path $root "linux\build-payload.ps1") | Out-Null
$info = Get-Content (Join-Path $payload "BUILD-INFO.txt") -Raw
Add-Line ("Payload rebuilt with the 1N-L reference: " + $(if ($info.Contains("1N-L self-test reference: present")) { "yes" } else { "NO" }))
$dP = Reset-Dir (Join-Path $out "payload-selftest1n")
$rcP = Invoke-World @("selftest1n", $dP, (Join-Path $payload "reference\longrun-selftest_2026-11-28"))
Add-Verdict "Payload selftest1n (its packaged reference)" ($rcP -eq 0) ((Get-Content (Join-Path $dP "selftest1n.txt") | Where-Object { $_ -like "RESULT*" }) -join " ")
$dS = Reset-Dir (Join-Path $out "payload-selftest-stage1")
$rcS = Invoke-World @("selftest", $dS, (Join-Path $payload "reference\plumbing-test_2026-11-22"))
Add-Verdict "Payload stage 1 selftest (90 files, unchanged WorldOS.cs)" ($rcS -eq 0) ((Get-Content (Join-Path $dS "selftest.txt") | Where-Object { $_ -like "Files*" -or $_ -like "RESULT*" }) -join " ")
$dN = Reset-Dir (Join-Path $out "payload-checks1n")
$rcN = Invoke-World @("checks1n", $dN)
Add-Verdict "Payload checks1n (.NET 10)" ($rcN -eq 0) ((Get-Content (Join-Path $dN "checks1n.txt") | Where-Object { $_ -like "Totals*" }) -join " ")

Add-Line ("Totals: $script:nPass pass, $script:nFail fail. Finished " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'"))
[IO.File]::WriteAllText((Join-Path $out "DONE.txt"), (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'"), $enc)
