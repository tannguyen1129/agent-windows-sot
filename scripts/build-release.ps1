param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained = $false,
    [string]$Version = "",
    [string]$OutputRoot = ""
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
if ([string]::IsNullOrWhiteSpace($OutputRoot)) {
    $OutputRoot = Join-Path $root "release"
}

$serviceProject = Join-Path $root "src\SOTExam.Agent.Service\SOTExam.Agent.Service.csproj"
$uiProject = Join-Path $root "src\SOTExam.Agent.UI\SOTExam.Agent.UI.csproj"
$releaseDir = Join-Path $OutputRoot $Version
$serviceOut = Join-Path $releaseDir "service"
$uiOut = Join-Path $releaseDir "ui"
$bundleDir = Join-Path $releaseDir "bundle"

New-Item -ItemType Directory -Force -Path $serviceOut,$uiOut,$bundleDir | Out-Null

Write-Host "Publishing service..."
& $dotnet publish $serviceProject -c $Configuration -r $Runtime --self-contained:$SelfContained -o $serviceOut /p:Version=$Version

Write-Host "Publishing UI..."
& $dotnet publish $uiProject -c $Configuration -r $Runtime --self-contained:$SelfContained -o $uiOut /p:Version=$Version

Copy-Item -Path (Join-Path $serviceOut "*") -Destination $bundleDir -Recurse -Force

# Prefer desktop runtime assemblies from UI output for overlapping files.
# This avoids mixing service-only facades (e.g. WindowsBase) with WPF runtime binaries.
$uiFiles = Get-ChildItem -Path $uiOut -Recurse -File
$forceUiOverwriteNames = @(
    "WindowsBase.dll",
    "PresentationCore.dll",
    "PresentationFramework.dll",
    "System.Xaml.dll",
    "wpfgfx_cor3.dll",
    "WindowsFormsIntegration.dll"
)
foreach ($file in $uiFiles) {
    $relative = $file.FullName.Substring($uiOut.Length).TrimStart('\')
    $target = Join-Path $bundleDir $relative
    $targetDir = Split-Path -Parent $target
    if (-not (Test-Path $targetDir)) {
        New-Item -ItemType Directory -Force -Path $targetDir | Out-Null
    }

    $forceOverwrite = $forceUiOverwriteNames -contains $file.Name
    if ($forceOverwrite -or -not (Test-Path $target)) {
        Copy-Item -Path $file.FullName -Destination $target -Force
    }
}
Copy-Item -Path (Join-Path $root "scripts\install-service.ps1") -Destination $bundleDir -Force
Copy-Item -Path (Join-Path $root "scripts\uninstall-service.ps1") -Destination $bundleDir -Force
Copy-Item -Path (Join-Path $root "scripts\configure-service-recovery.ps1") -Destination $bundleDir -Force
Copy-Item -Path (Join-Path $root "scripts\register-ui-startup.ps1") -Destination $bundleDir -Force
Copy-Item -Path (Join-Path $root "scripts\unregister-ui-startup.ps1") -Destination $bundleDir -Force

$zipPath = Join-Path $releaseDir "sot-exam-agent-$Version-$Runtime.zip"
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Compress-Archive -Path (Join-Path $bundleDir "*") -DestinationPath $zipPath -CompressionLevel Optimal

$hash = Get-FileHash -Path $zipPath -Algorithm SHA256
$shaPath = "$zipPath.sha256"
"$($hash.Hash)  $(Split-Path -Leaf $zipPath)" | Out-File -FilePath $shaPath -Encoding ascii -Force

$manifest = @{
    version = $Version
    runtime = $Runtime
    configuration = $Configuration
    selfContained = [bool]$SelfContained
    generatedAtUtc = (Get-Date).ToUniversalTime().ToString("O")
    packageZip = (Split-Path -Leaf $zipPath)
    packageSha256 = $hash.Hash
} | ConvertTo-Json -Depth 4

$manifestPath = Join-Path $releaseDir "manifest.json"
$manifest | Out-File -FilePath $manifestPath -Encoding utf8 -Force

Write-Host "Release built:"
Write-Host " - $zipPath"
Write-Host " - $shaPath"
Write-Host " - $manifestPath"
