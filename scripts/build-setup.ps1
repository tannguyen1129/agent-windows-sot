param(
    [string]$Version = "",
    [string]$MsiPath = "",
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$OutputDir = ""
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$dotnet = "C:\Program Files\dotnet\dotnet.exe"
if (-not (Test-Path $dotnet)) {
    $dotnet = "dotnet"
}

if ([string]::IsNullOrWhiteSpace($Version)) {
    $Version = (Get-Date -Format "yyyy.MM.dd.HHmm")
}

if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Join-Path $root "release\$Version"
}
$OutputDir = [System.IO.Path]::GetFullPath($OutputDir)
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

if ([string]::IsNullOrWhiteSpace($MsiPath)) {
    $MsiPath = Join-Path $OutputDir "SOTGuard.$Version.$Runtime.msi"
}
$MsiPath = [System.IO.Path]::GetFullPath($MsiPath)
if (-not (Test-Path $MsiPath)) {
    throw "MSI not found at $MsiPath. Build MSI first."
}

$wixProj = Join-Path $root "installer\SOTExam.Agent.Bootstrapper.wixproj"
$setupPath = Join-Path $OutputDir "SOTGuard.Setup.$Version.$Runtime.exe"

Write-Host "Building setup bootstrapper..."
& $dotnet build $wixProj `
    -c $Configuration `
    /p:ProductVersion=$Version `
    /p:MsiPath=$MsiPath `
    /p:OutputName="SOTGuard.Setup.$Version.$Runtime" `
    /p:OutputPath=$OutputDir

if (-not (Test-Path $setupPath)) {
    $fallback = Get-ChildItem -Path $OutputDir -Filter "SOTGuard.Setup.*.exe" | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($fallback) {
        $setupPath = $fallback.FullName
    }
}

if (-not (Test-Path $setupPath)) {
    throw "Setup EXE output not found in $OutputDir"
}

$hash = Get-FileHash -Path $setupPath -Algorithm SHA256
$shaPath = "$setupPath.sha256"
"$($hash.Hash)  $(Split-Path -Leaf $setupPath)" | Out-File -FilePath $shaPath -Encoding ascii -Force

Write-Host "Setup built:"
Write-Host " - $setupPath"
Write-Host " - $shaPath"
