# negative-control-selftest.ps1 - checks that the self-test CAN fail. Written 2026-11-23.
# Copies the payload's reference files to a temporary folder, changes one number (the births count on line 3 of
# armB_seed4_samples.csv to 999999), and runs the self-test against that copy. Expected: 89 of 90, RESULT: FAIL, exit 1.
# Usage:  powershell -NoProfile -File "<project>\world-os\linux\negative-control-selftest.ps1"
# Output: world-os\results\selftest-negative-control_<date>\negative-control.txt (the temporary copy is deleted)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$p = Join-Path $here "build\world-os-payload"
$s = Join-Path ([IO.Path]::GetTempPath()) ("worldos-negctl-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Force (Join-Path $s "ref") | Out-Null
Copy-Item (Join-Path $p "reference\plumbing-test_2026-11-22\*") (Join-Path $s "ref")
$f = Join-Path $s "ref\armB_seed4_samples.csv"
$t = [IO.File]::ReadAllText($f); $lines = $t -split "`r?`n"
$old = $lines[2]; $new = $old -replace '^(\d+),(\d+),', '$1,999999,'
if ($old -eq $new) { throw "The tamper changed nothing; the control would be empty." }
[IO.File]::WriteAllText($f, $t.Replace($old, $new))
$res = Join-Path $root ("results\selftest-negative-control_" + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd"))
New-Item -ItemType Directory -Force $res | Out-Null
$text = & dotnet (Join-Path $p "bin\world.dll") selftest (Join-Path $s "out") (Join-Path $s "ref")
$code = $LASTEXITCODE
$body = "Negative control: one reference number changed (armB_seed4_samples.csv line 3, births -> 999999). Expected FAIL, exit 1.`r`n" +
        "Changed line was: $old`r`n`r`n" + ($text -join "`r`n") + "`r`nexit code: $code`r`n" +
        $(if ($code -eq 1 -and ($text -join "`n") -match "RESULT: FAIL") { "CONTROL OK: the self-test detected the change.`r`n" } else { "CONTROL FAILED: the self-test did not detect the change.`r`n" })
[IO.File]::WriteAllText((Join-Path $res "negative-control.txt"), $body, (New-Object Text.UTF8Encoding($false)))
Remove-Item -Recurse -Force $s
$body
