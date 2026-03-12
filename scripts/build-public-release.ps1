param(
    [string]$Version = "",
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained = $true,
    [switch]$UseExistingArtifacts,
    [switch]$SignWithDevCert,
    [string]$PfxPath = "",
    [string]$Password = ""
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($Version)) {
    $Version = (Get-Date -Format "yyyy.MM.dd.HHmm")
}

$releaseDir = Join-Path $root "release\$Version"
$setupExeName = "SOTGuard.Setup.$Version.$Runtime.exe"
$setupExePath = Join-Path $releaseDir $setupExeName
$setupShaPath = "$setupExePath.sha256"

if (-not $UseExistingArtifacts) {
    if ($SelfContained) {
        & (Join-Path $PSScriptRoot "build-release.ps1") -Configuration $Configuration -Runtime $Runtime -Version $Version -SelfContained
    }
    else {
        & (Join-Path $PSScriptRoot "build-release.ps1") -Configuration $Configuration -Runtime $Runtime -Version $Version
    }

    & (Join-Path $PSScriptRoot "build-msi.ps1") -Version $Version -BundleDir (Join-Path $releaseDir "bundle") -Configuration $Configuration -Runtime $Runtime
    & (Join-Path $PSScriptRoot "build-setup.ps1") -Version $Version -Configuration $Configuration -Runtime $Runtime
}

if (-not (Test-Path $setupExePath)) {
    throw "Setup EXE not found: $setupExePath"
}
if (-not (Test-Path $setupShaPath)) {
    throw "Setup SHA not found: $setupShaPath"
}

if ($SignWithDevCert) {
    if ([string]::IsNullOrWhiteSpace($PfxPath) -or [string]::IsNullOrWhiteSpace($Password)) {
        throw "Use -PfxPath and -Password when -SignWithDevCert is enabled."
    }
    & (Join-Path $PSScriptRoot "sign-local-dev.ps1") -TargetRoot $releaseDir -PfxPath $PfxPath -Password $Password
}

$publicDir = Join-Path $releaseDir "public"
if (Test-Path $publicDir) {
    Remove-Item $publicDir -Recurse -Force
}
New-Item -ItemType Directory -Path $publicDir | Out-Null

Copy-Item $setupExePath (Join-Path $publicDir "SOTGuard.Setup.win-x64.exe") -Force
Copy-Item $setupShaPath (Join-Path $publicDir "SOTGuard.Setup.win-x64.exe.sha256") -Force

$installReadme = @"
SOTGuard - Public Installer

For student installation:
1. Run SOTGuard.Setup.win-x64.exe
2. If SmartScreen appears, click More info -> Run anyway
3. Click Install in setup UI
"@
$installReadme | Out-File (Join-Path $publicDir "README-INSTALL.txt") -Encoding ascii -Force

$publicZip = Join-Path $releaseDir "public-installer-$Version.zip"
if (Test-Path $publicZip) {
    Remove-Item $publicZip -Force
}
Compress-Archive -Path (Join-Path $publicDir "*") -DestinationPath $publicZip -CompressionLevel Optimal
$zipHash = Get-FileHash -Path $publicZip -Algorithm SHA256
"$($zipHash.Hash)  $(Split-Path -Leaf $publicZip)" | Out-File "$publicZip.sha256" -Encoding ascii -Force

Write-Host "Public release ready:"
Write-Host " - $publicDir"
Write-Host " - $publicZip"
Write-Host " - $publicZip.sha256"
