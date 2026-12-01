# run-stage1N.ps1 - World OS stage 1N: the 40 scored runs (N-A, N-B, N-C, N-A3 x seeds 0-9) plus the drive-only null
# (design NESS-stage1N_design_v0.2 sections 4 and 9). Run the checks (run-stage1N-checks.ps1) first: they must pass.
# Usage:  powershell -NoProfile -File "<project>\world-os\run\run-stage1N.ps1" [-Threads 7]
#   Long: about 40-60 minutes on 7 threads. Start it detached (Start-Process), so it survives the session.
# Output: world-os\results\stage1N\<arm>_seed<k>_{samples,energy,switches,summary}.csv, progress.txt, runs.txt, DONE.txt
param([int]$Threads = 7)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$src = Join-Path $root "src\WorldOS1N.cs"
$out = Join-Path $root "results\stage1N"
New-Item -ItemType Directory -Force $out | Out-Null
[Environment]::CurrentDirectory = $out
if (-not ("WorldOS1N" -as [type])) {
    $cp = New-Object System.CodeDom.Compiler.CompilerParameters
    $cp.CompilerOptions = "/optimize+"
    [void]$cp.ReferencedAssemblies.Add("System.dll")
    [void]$cp.ReferencedAssemblies.Add("System.Core.dll")
    $cp.GenerateInMemory = $true
    Add-Type -Path $src -CompilerParameters $cp
}
$enc = New-Object Text.UTF8Encoding($false)
$t0 = (Get-Date).ToUniversalTime()
$hash = (Get-FileHash $src -Algorithm SHA256).Hash
[IO.File]::WriteAllText((Join-Path $out "progress.txt"), "Started " + $t0.ToString("yyyy-MM-dd HH:mm 'UTC'") + ", $Threads threads, source SHA-256 $hash`r`n", $enc)
$runs = [WorldOS1N]::RunAll1N($out, $Threads)
$runs = "Stage 1N scored runs, started " + $t0.ToString("yyyy-MM-dd HH:mm 'UTC'") + ", finished " + (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'") + ", source SHA-256 $hash`r`n" + $runs
[IO.File]::WriteAllText((Join-Path $out "runs.txt"), $runs, $enc)
[IO.File]::WriteAllText((Join-Path $out "DONE.txt"), (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'"), $enc)
