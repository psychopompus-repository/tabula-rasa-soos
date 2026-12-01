# run-stage1.ps1 - World OS stage 1: the 30 scored runs (arms A, B, C x seeds 0-9), then the scoring of P1-P7.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-stage1.ps1" [-Units 2000000000] [-Threads 7] [-ScoreOnly] [-Sealed]
#   -Sealed     run only: print nothing about the results, do not score; write a SHA-256 seal over every output file
#               (results\stage1\SEAL.txt). Used when predictions by others are still to be registered (2026-11-23).
#   -ScoreOnly  score existing outputs (e.g. after unsealing); first checks them against SEAL.txt if it exists.
# Output: world-os\results\stage1\arm<A|B|C>_seed<k>_{samples,switches,summary}.csv, runs.txt, verdicts.txt, SEAL.txt
# Run the sanity checks (run-sanity.ps1) first; the design requires S1-S3 to pass before any scored run.
param([long]$Units = 2000000000, [int]$Threads = 7, [switch]$ScoreOnly, [switch]$Sealed)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$src = Join-Path $root "src\WorldOS.cs"
$out = Join-Path $root "results\stage1"
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out

if (-not ("WorldOS" -as [type])) {
    $cp = New-Object System.CodeDom.Compiler.CompilerParameters
    $cp.CompilerOptions = "/optimize+"
    [void]$cp.ReferencedAssemblies.Add("System.dll")
    [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
    $cp.GenerateInMemory = $true
    Add-Type -Path $src -CompilerParameters $cp
}
$enc = New-Object Text.UTF8Encoding($false)

function Get-SealLines {
    $files = Get-ChildItem $out -File | Where-Object { $_.Name -like "arm*_seed*" -or $_.Name -eq "runs.txt" } | Sort-Object Name
    $lines = foreach ($f in $files) { (Get-FileHash $f.FullName -Algorithm SHA256).Hash.ToLower() + "  " + $f.Name }
    return ,$lines
}

if (-not $ScoreOnly) {
    $t0 = (Get-Date).ToUniversalTime()
    $runs = [WorldOS]::RunAll($Units, $out, $Threads)
    $runs = "Stage 1 runs, $Units world time units each, started " + $t0.ToString("yyyy-MM-dd HH:mm 'UTC'") + ", finished " + (Get-Date).ToUniversalTime().ToString("HH:mm 'UTC'") + "`r`n" + $runs
    [IO.File]::WriteAllText((Join-Path $out "runs.txt"), $runs, $enc)
    if ($Sealed) {
        $lines = Get-SealLines
        $body = ($lines -join "`r`n")
        $sha = [Security.Cryptography.SHA256]::Create()
        $all = ($sha.ComputeHash($enc.GetBytes($body)) | ForEach-Object { $_.ToString("x2") }) -join ""
        $seal = "SEALED stage 1 outputs, written " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ". Not scored, not opened.`r`n" +
                "Combined seal (SHA-256 of the lines below, joined with CRLF): $all`r`n" + $body + "`r`n"
        [IO.File]::WriteAllText((Join-Path $out "SEAL.txt"), $seal, $enc)
        "Sealed. $($lines.Count) files. Combined seal: $all"
        return
    }
    $runs
}
$sealPath = Join-Path $out "SEAL.txt"
if (Test-Path $sealPath) {
    $expected = (Get-Content $sealPath -Encoding UTF8 | Select-Object -Skip 2) | Where-Object { $_.Trim().Length -gt 0 }
    $now = Get-SealLines
    if ((Compare-Object $expected $now -SyncWindow 0) -ne $null) { throw "Outputs differ from SEAL.txt; refusing to score." }
    "Seal verified: outputs unchanged since sealing."
}
$v = [WorldOS]::Score($out)
[IO.File]::WriteAllText((Join-Path $out "verdicts.txt"), $v, $enc)
$v
