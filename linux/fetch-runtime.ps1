# fetch-runtime.ps1 - downloads the official .NET runtime for Linux x64 and checks it. Written 2026-11-23.
# The ONLY network step of the whole World OS build, run on this Windows machine, never on the world machine.
# Source: Microsoft's release metadata, https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json,
# which lists each file's URL and SHA-512. The file is kept only if its SHA-512 matches that list.
# (That list comes from the same server as the file, so this checks the download, not the server.)
# Usage:  powershell -NoProfile -File "<project>\world-os\linux\fetch-runtime.ps1" [-Version 10.0.7]
# Default version = the .NET 10 runtime installed on this Windows machine, so the self-test here and there use the same patch.
# Output: world-os\linux\downloads\dotnet-runtime-<version>-linux-x64.tar.gz (about 30-35 MB) and fetch-log.txt
param([string]$Version = "")
$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$dl = Join-Path $here "downloads"
New-Item -ItemType Directory -Force $dl | Out-Null
if (-not $Version) {
    $v = Get-ChildItem "C:\Program Files\dotnet\shared\Microsoft.NETCore.App" -Directory | Where-Object { $_.Name -like "10.*" } | Sort-Object { [version]$_.Name } | Select-Object -Last 1
    if (-not $v) { throw "No local .NET 10 runtime; pass -Version" }
    $Version = $v.Name
}
$metaUrl = "https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json"
$metaPath = Join-Path $dl "releases-10.0.json"
Invoke-WebRequest -Uri $metaUrl -OutFile $metaPath -UseBasicParsing
$meta = Get-Content $metaPath -Raw -Encoding UTF8 | ConvertFrom-Json
$rel = $meta.releases | Where-Object { $_.runtime.version -eq $Version } | Select-Object -First 1
if (-not $rel) { throw "Runtime $Version not found in $metaUrl" }
$file = $rel.runtime.files | Where-Object { $_.name -eq "dotnet-runtime-linux-x64.tar.gz" } | Select-Object -First 1
if (-not $file) { throw "No linux-x64 tarball listed for $Version" }
$target = Join-Path $dl ("dotnet-runtime-$Version-linux-x64.tar.gz")
Invoke-WebRequest -Uri $file.url -OutFile $target -UseBasicParsing
$got = (Get-FileHash $target -Algorithm SHA512).Hash.ToLower()
if ($got -ne $file.hash.ToLower()) { Remove-Item $target; throw "SHA-512 MISMATCH for $($file.url): file deleted" }
$log = "Fetched " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + "`r`n" +
       "Runtime $Version, released $($rel.'release-date')`r`nURL: $($file.url)`r`nSHA-512 (matches releases.json): $got`r`n" +
       "SHA-256: " + (Get-FileHash $target -Algorithm SHA256).Hash.ToLower() + "`r`n"
[IO.File]::WriteAllText((Join-Path $dl "fetch-log.txt"), $log, (New-Object Text.UTF8Encoding($false)))
$log
"Now run build-payload.ps1 again; it will include this runtime."
