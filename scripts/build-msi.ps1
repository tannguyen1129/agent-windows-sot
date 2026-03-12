param(
    [string]$Version = "",
    [string]$BundleDir = "",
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

function Convert-ToMsiVersion([string]$inputVersion) {
    $v = $inputVersion -replace '[^0-9\.]', '.'
    $parts = $v.Split('.', [System.StringSplitOptions]::RemoveEmptyEntries)
    while ($parts.Count -lt 4) { $parts += "0" }

    $p0 = [int]$parts[0]
    $p1 = [int]$parts[1]
    $p2 = [int]$parts[2]
    $p3 = [int]$parts[3]

    if ($p0 -gt 255) {
        $major = [Math]::Max(1, $p0 - 2000)
        if ($major -gt 255) { $major = $major % 255 }
    } else {
        $major = [Math]::Max(1, $p0)
    }

    $minor = [Math]::Min(255, [Math]::Max(0, $p1))
    $build = [Math]::Min(65535, [Math]::Max(0, ($p2 * 100 + ($p3 % 100))))
    return "$major.$minor.$build"
}

$msiVersion = Convert-ToMsiVersion $Version

if ([string]::IsNullOrWhiteSpace($BundleDir)) {
    $candidate = Join-Path $root "release\$Version\bundle"
    if (Test-Path $candidate) {
        $BundleDir = $candidate
    }
}

if ([string]::IsNullOrWhiteSpace($BundleDir) -or -not (Test-Path $BundleDir)) {
    throw "BundleDir not found. Provide -BundleDir or run build-release first."
}
$BundleDir = (Resolve-Path $BundleDir).Path

if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Join-Path $root "release\$Version"
}
$OutputDir = [System.IO.Path]::GetFullPath($OutputDir)
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

$wixProj = Join-Path $root "installer\SOTExam.Agent.Installer.wixproj"
$generatedWxs = Join-Path $root "installer\GeneratedFiles.wxs"
$msiPath = Join-Path $OutputDir "SOTGuard.$Version.$Runtime.msi"

function New-SafeId([string]$prefix, [string]$value) {
    $sanitized = ($value -replace '[^A-Za-z0-9_\.]', '_')
    if ($sanitized.Length -gt 52) {
        $sanitized = $sanitized.Substring($sanitized.Length - 52)
    }
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($value)
    $sha = [System.Security.Cryptography.SHA256]::Create()
    $hash = $sha.ComputeHash($bytes)
    $suffix = ([BitConverter]::ToString($hash).Replace("-", "").Substring(0, 8)).ToLowerInvariant()
    return "$prefix$sanitized`_$suffix"
}

$exclude = @("SOTExam.Agent.Service.exe", "SOTExam.Agent.UI.exe")
$payloadFiles = Get-ChildItem -Path $BundleDir -File | Where-Object { $exclude -notcontains $_.Name }

$xml = New-Object System.Text.StringBuilder
[void]$xml.AppendLine('<Wix xmlns="http://wixtoolset.org/schemas/v4/wxs">')
[void]$xml.AppendLine('  <Fragment>')
[void]$xml.AppendLine('    <DirectoryRef Id="INSTALLFOLDER">')
foreach ($file in $payloadFiles) {
    $id = New-SafeId "cmp_" $file.Name
    $fileId = New-SafeId "fil_" $file.Name
    $source = $file.FullName.Replace('&', '&amp;')
    [void]$xml.AppendLine("      <Component Id=""$id"" Guid=""*"">")
    [void]$xml.AppendLine("        <File Id=""$fileId"" Source=""$source"" KeyPath=""yes"" />")
    [void]$xml.AppendLine('      </Component>')
}
[void]$xml.AppendLine('    </DirectoryRef>')
[void]$xml.AppendLine('  </Fragment>')
[void]$xml.AppendLine('  <Fragment>')
[void]$xml.AppendLine('    <ComponentGroup Id="GeneratedPayloadFiles">')
foreach ($file in $payloadFiles) {
    $id = New-SafeId "cmp_" $file.Name
    [void]$xml.AppendLine("      <ComponentRef Id=""$id"" />")
}
[void]$xml.AppendLine('    </ComponentGroup>')
[void]$xml.AppendLine('  </Fragment>')
[void]$xml.AppendLine('</Wix>')
$xml.ToString() | Out-File -FilePath $generatedWxs -Encoding utf8 -Force

Write-Host "Building MSI..."
& $dotnet build $wixProj `
    -c $Configuration `
    /p:BundleDir=$BundleDir `
    /p:ProductVersion=$msiVersion `
    /p:OutputName="SOTGuard.$Version.$Runtime" `
    /p:OutputPath=$OutputDir

if (-not (Test-Path $msiPath)) {
    $fallback = Get-ChildItem -Path $OutputDir -Filter "*.msi" | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($fallback) {
        $msiPath = $fallback.FullName
    }
}

if (-not (Test-Path $msiPath)) {
    throw "MSI output not found in $OutputDir"
}

$hash = Get-FileHash -Path $msiPath -Algorithm SHA256
$shaPath = "$msiPath.sha256"
"$($hash.Hash)  $(Split-Path -Leaf $msiPath)" | Out-File -FilePath $shaPath -Encoding ascii -Force

Write-Host "MSI built:"
Write-Host " - $msiPath"
Write-Host " - $shaPath"
