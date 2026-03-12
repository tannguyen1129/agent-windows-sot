param(
    [string]$Version = "",
    [string]$ReleaseRoot = ""
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($ReleaseRoot)) {
    $ReleaseRoot = Join-Path $root "release"
}

if ([string]::IsNullOrWhiteSpace($Version)) {
    $latest = Get-ChildItem $ReleaseRoot -Directory | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $latest) {
        throw "No release directory found in $ReleaseRoot"
    }
    $Version = $latest.Name
}

$releaseDir = Join-Path $ReleaseRoot $Version
if (-not (Test-Path $releaseDir)) {
    throw "Release directory not found: $releaseDir"
}

$setupExe = Join-Path $releaseDir "SOTGuard.Setup.$Version.win-x64.exe"
$setupSha = "$setupExe.sha256"
$certPath = Join-Path $root ".certs\codesign-dev.cer"
if (-not (Test-Path $setupExe)) { throw "Setup EXE not found: $setupExe" }
if (-not (Test-Path $setupSha)) { throw "Setup SHA256 not found: $setupSha" }
if (-not (Test-Path $certPath)) { throw "Cert file not found: $certPath" }

$kitDir = Join-Path $releaseDir "temporary-public-kit"
if (Test-Path $kitDir) {
    Remove-Item $kitDir -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $kitDir | Out-Null

Copy-Item $setupExe (Join-Path $kitDir "SOTGuard.Setup.win-x64.exe") -Force
Copy-Item $setupSha (Join-Path $kitDir "SOTGuard.Setup.win-x64.exe.sha256") -Force
Copy-Item $certPath (Join-Path $kitDir "codesign-dev.cer") -Force
Copy-Item (Join-Path $root "scripts\bootstrap-install.ps1") (Join-Path $kitDir "bootstrap-install.ps1") -Force
Copy-Item (Join-Path $root "scripts\bootstrap-install.cmd") (Join-Path $kitDir "bootstrap-install.cmd") -Force

$readme = @"
SOT Exam Guard Temporary Installer Kit

How to install on student machine:
1. Right-click bootstrap-install.cmd and choose "Run as administrator".
2. Accept UAC prompt.
3. Wait for setup wizard to finish.
4. Script will auto-verify local health endpoint.

Files:
- SOTGuard.Setup.win-x64.exe
- codesign-dev.cer
- bootstrap-install.cmd
- bootstrap-install.ps1
"@

$readme | Out-File (Join-Path $kitDir "README.txt") -Encoding ascii -Force

$zipPath = Join-Path $releaseDir "temporary-public-kit-$Version.zip"
if (Test-Path $zipPath) {
    Remove-Item $zipPath -Force
}
Compress-Archive -Path (Join-Path $kitDir "*") -DestinationPath $zipPath -CompressionLevel Optimal

$hash = Get-FileHash -Path $zipPath -Algorithm SHA256
"$($hash.Hash)  $(Split-Path -Leaf $zipPath)" | Out-File "$zipPath.sha256" -Encoding ascii -Force

Write-Host "Temporary distribution kit built:"
Write-Host " - $kitDir"
Write-Host " - $zipPath"
Write-Host " - $zipPath.sha256"
