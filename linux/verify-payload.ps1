# verify-payload.ps1 - rebuilds the World OS payload and runs its three self-tests here under .NET 10. Written 2026-11-28.
# The same three jobs the installer queues first on the Linux machine: selftest (stage 1, 90 files), selftest1n (1N-L, 22 files), checks1n.
# Usage:  powershell -NoProfile -File "<project>\world-os\linux\verify-payload.ps1"      (about 3-5 minutes)
# Output: world-os\results\payload-verify_<date>\verify.txt
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$p = Join-Path $here "build\world-os-payload"
$out = Join-Path $root ("results\payload-verify_" + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd"))
if (Test-Path $out) { Remove-Item -Recurse -Force $out }; New-Item -ItemType Directory -Force $out | Out-Null
& powershell -NoProfile -File (Join-Path $here "build-payload.ps1") | Out-Null
if ($LASTEXITCODE -ne 0) { throw "build-payload.ps1 failed" }
$dotnet = "C:\Program Files\dotnet\dotnet.exe"; $dll = Join-Path $p "bin\world.dll"
$lines = @("Payload verify, " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'")) + @(Get-Content (Join-Path $p "BUILD-INFO.txt"))
& $dotnet $dll selftest (Join-Path $out "selftest") (Join-Path $p "reference\plumbing-test_2026-11-22") | Out-Null; $r1 = $LASTEXITCODE
& $dotnet $dll selftest1n (Join-Path $out "selftest1n") (Join-Path $p "reference\longrun-selftest_2026-11-28") | Out-Null; $r2 = $LASTEXITCODE
& $dotnet $dll checks1n (Join-Path $out "checks1n") | Out-Null; $r3 = $LASTEXITCODE
$lines += "selftest exit ${r1}: " + ((Get-Content (Join-Path $out "selftest\selftest.txt") | Where-Object { $_ -like "RESULT*" }) -join " ")
$lines += "selftest1n exit ${r2}: " + ((Get-Content (Join-Path $out "selftest1n\selftest1n.txt") | Where-Object { $_ -like "RESULT*" }) -join " ")
$lines += "checks1n exit ${r3}: " + ((Get-Content (Join-Path $out "checks1n\checks1n.txt") | Where-Object { $_ -like "Totals*" }) -join " ")
$lines += "Payload files (SHA256SUMS lines): " + @(Get-Content (Join-Path $p "SHA256SUMS")).Count
[IO.File]::WriteAllText((Join-Path $out "verify.txt"), ($lines -join "`r`n") + "`r`n", (New-Object Text.UTF8Encoding($false)))
$lines
