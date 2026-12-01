# build-payload.ps1 - builds the World OS payload for the dedicated Debian machine. Written 2026-11-23.
# Design: world-os\linux\LINUX-IMAGE_design_v0.1_2026-11-23.md
# Usage:  powershell -NoProfile -File "<project>\world-os\linux\build-payload.ps1"
# Needs on this Windows machine: the .NET Framework C# compiler (csc.exe, part of Windows) and a .NET 10 runtime
# (its assemblies are the compile references). No SDK, no network.
# Output: world-os\linux\build\world-os-payload\  (copy this whole folder to a USB stick)
# The .NET runtime for Linux is NOT downloaded here: put dotnet-runtime-10.0.*-linux-x64.tar.gz in world-os\linux\downloads\
# (fetch-runtime.ps1 downloads and checks it); without it the payload is built but marked incomplete.
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$out = Join-Path $here "build\world-os-payload"
$enc = New-Object Text.UTF8Encoding($false)

# 1. compiler and references
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw "csc.exe not found at $csc" }
$rtBase = "C:\Program Files\dotnet\shared\Microsoft.NETCore.App"
$rtDir = Get-ChildItem $rtBase -Directory | Where-Object { $_.Name -like "10.*" } | Sort-Object { [version]$_.Name } | Select-Object -Last 1
if (-not $rtDir) { throw "No .NET 10 runtime found in $rtBase" }
$refNames = "System.Private.CoreLib.dll","System.Runtime.dll","System.Console.dll","System.Collections.dll",
            "System.Threading.Tasks.Parallel.dll","System.Runtime.InteropServices.RuntimeInformation.dll",
            "System.Runtime.InteropServices.dll","System.Linq.dll",
            "System.Security.Cryptography.dll","System.IO.FileSystem.DriveInfo.dll","System.Collections.NonGeneric.dll"   # added 2026-11-28 for 1N-L
$refs = $refNames | ForEach-Object { "/r:" + (Join-Path $rtDir.FullName $_) }

# 2. clean output
if (Test-Path $out) { Remove-Item -Recurse -Force $out }
foreach ($d in "bin","src","reference\plumbing-test_2026-11-22","reference\longrun-selftest_2026-11-28","dotnet") { New-Item -ItemType Directory -Force (Join-Path $out $d) | Out-Null }

# 3. compile (WorldOS.cs unchanged; WorldOS1N.cs = the stage 1N world, with only "partial" added; WorldOS1NLong.cs = the long run; WorldMain.cs)
$srcWorld = Join-Path $root "src\WorldOS.cs"; $srcMain = Join-Path $root "src\WorldMain.cs"
$src1N = Join-Path $root "src\WorldOS1N.cs"; $srcLong = Join-Path $root "src\WorldOS1NLong.cs"
$outArg = "/out:" + (Join-Path $out "bin\world.dll")
& $csc /nologo /nostdlib+ /noconfig /optimize+ /target:exe /platform:anycpu $outArg $refs $srcWorld $src1N $srcLong $srcMain
if ($LASTEXITCODE -ne 0) { throw "Compile failed" }
$rc = '{ "runtimeOptions": { "tfm": "net10.0", "framework": { "name": "Microsoft.NETCore.App", "version": "10.0.0" }, "rollForward": "LatestPatch", "configProperties": { "System.Globalization.Invariant": true, "System.GC.Server": false } } }'
[IO.File]::WriteAllText((Join-Path $out "bin\world.runtimeconfig.json"), $rc + "`n", $enc)
Copy-Item $srcWorld, $src1N, $srcLong, $srcMain (Join-Path $out "src")

# 4. the reference worlds for the self-tests:
#    the 2026-11-22 plumbing test (stage 1, made on Windows / .NET Framework), and
#    the 1N-L self-test reference (made on Windows / .NET 10 by run\run-longrun-checks.ps1; missing on the very first build)
Copy-Item (Join-Path $root "results\plumbing-test_2026-11-22\*.csv") (Join-Path $out "reference\plumbing-test_2026-11-22")
$ref1L = Join-Path $root "results\longrun-checks_2026-11-28\selftest1n-reference"
$has1L = Test-Path (Join-Path $ref1L "epochs.csv")
if ($has1L) { Copy-Item (Join-Path $ref1L "*.csv") (Join-Path $out "reference\longrun-selftest_2026-11-28") }

# 5. Linux scripts, forced to LF line endings
foreach ($f in Get-ChildItem (Join-Path $here "files") -File) {
    $t = [IO.File]::ReadAllText($f.FullName).Replace("`r`n", "`n")
    [IO.File]::WriteAllText((Join-Path $out $f.Name), $t, $enc)
}

# 6. the Linux .NET runtime, if it has been downloaded
$tar = Get-ChildItem (Join-Path $here "downloads") -Filter "dotnet-runtime-10.0.*-linux-x64.tar.gz" -ErrorAction SilentlyContinue | Sort-Object Name | Select-Object -Last 1
if ($tar) { Copy-Item $tar.FullName (Join-Path $out "dotnet") }

# 7. build info and checksums (sha256sum format, LF, relative paths)
$cscVer = (Get-Item $csc).VersionInfo.FileVersion
$hWorld = (Get-FileHash $srcWorld -Algorithm SHA256).Hash.ToLower()
$info = "World OS payload, built " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + "`n" +
        "Compiler: csc.exe $cscVer (C# 5), /optimize+ (this compiler has no /deterministic, so world.dll's bytes change per build; the source hash below is what identifies it), references from .NET runtime " + $rtDir.Name + "`n" +
        "Target runtime: Microsoft.NETCore.App 10.0.x (rollForward LatestPatch), invariant globalization`n" +
        "WorldOS.cs SHA-256: $hWorld (stage 1's world: the file of the plumbing test and the stage 1 runs, a7c5071c..., plus the scoring and rerun code added 2026-11-26; recorded in STAGE-0-1_design_v0.1 as 6fbbd150...)`n" +
        "WorldOS1N.cs SHA-256: " + (Get-FileHash $src1N -Algorithm SHA256).Hash.ToLower() + " (stage 1N's world; FC2F1A15... plus only the keyword 'partial')`n" +
        "WorldOS1NLong.cs SHA-256: " + (Get-FileHash $srcLong -Algorithm SHA256).Hash.ToLower() + " (1N-L: epochs, checkpoints, the automatic pause)`n" +
        "1N-L self-test reference: " + $(if ($has1L) { "present" } else { "MISSING - run run\run-longrun-checks.ps1, then build again; selftest1n will fail" }) + "`n" +
        "Linux runtime tarball: " + $(if ($tar) { $tar.Name + " SHA-256 " + (Get-FileHash $tar.FullName -Algorithm SHA256).Hash.ToLower() } else { "MISSING - payload incomplete, install-world.sh will refuse" }) + "`n"
[IO.File]::WriteAllText((Join-Path $out "BUILD-INFO.txt"), $info, $enc)
$readme = Join-Path $here "README-INSTALL.txt"
if (Test-Path $readme) { [IO.File]::WriteAllText((Join-Path $out "README-INSTALL.txt"), [IO.File]::ReadAllText($readme).Replace("`r`n", "`n"), $enc) }
$lines = Get-ChildItem $out -Recurse -File | Where-Object { $_.Name -ne "SHA256SUMS" } | Sort-Object FullName | ForEach-Object {
    (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLower() + "  " + $_.FullName.Substring($out.Length + 1).Replace("\", "/")
}
[IO.File]::WriteAllText((Join-Path $out "SHA256SUMS"), (($lines -join "`n") + "`n"), $enc)
$info
"Payload: $out ($($lines.Count) files + SHA256SUMS)"
