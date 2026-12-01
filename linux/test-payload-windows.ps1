# test-payload-windows.ps1 - runs the built payload's self-test on THIS Windows machine under .NET 10. Written 2026-11-23.
# It checks one of the two changes the Linux machine brings (the runtime: .NET Framework 4.8 -> .NET 10).
# The other change (the OS and its maths library: Windows -> Linux/glibc) can only be checked on the Linux machine,
# where the same self-test is the first job after install.
# Usage:  powershell -NoProfile -File "<project>\world-os\linux\test-payload-windows.ps1"
# Output: world-os\results\selftest-windows-net10_<date>\ (selftest.txt plus the 90 re-run files)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$p = Join-Path $here "build\world-os-payload"
$out = Join-Path $root ("results\selftest-windows-net10_" + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd"))
& dotnet (Join-Path $p "bin\world.dll") selftest $out (Join-Path $p "reference\plumbing-test_2026-11-22")
"exit code: $LASTEXITCODE"
