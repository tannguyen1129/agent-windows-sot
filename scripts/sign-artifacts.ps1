param(
    [string]$TargetRoot = "",
    [string]$TimestampUrl = "http://timestamp.digicert.com"
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($TargetRoot) -or -not (Test-Path $TargetRoot)) {
    throw "TargetRoot is required and must exist."
}

$pfxBase64 = $env:CODE_SIGN_PFX_BASE64
$pfxPassword = $env:CODE_SIGN_PASSWORD
if ([string]::IsNullOrWhiteSpace($pfxBase64) -or [string]::IsNullOrWhiteSpace($pfxPassword)) {
    Write-Host "Signing secrets not provided. Skipping signing."
    exit 0
}

$signtool = Get-Command signtool.exe -ErrorAction SilentlyContinue
if (-not $signtool) {
    throw "signtool.exe not found on PATH."
}

$tempDir = Join-Path $env:TEMP "sot-signing"
New-Item -ItemType Directory -Force -Path $tempDir | Out-Null
$pfxPath = Join-Path $tempDir "codesign.pfx"

[IO.File]::WriteAllBytes($pfxPath, [Convert]::FromBase64String($pfxBase64))

$patterns = @("*.exe", "*.dll", "*.msi")
$files = foreach ($pattern in $patterns) {
    Get-ChildItem -Path $TargetRoot -Recurse -File -Filter $pattern
}
$files = $files | Sort-Object FullName -Unique

foreach ($file in $files) {
    Write-Host "Signing $($file.FullName)"
    & $signtool.Source sign `
        /fd SHA256 `
        /f $pfxPath `
        /p $pfxPassword `
        /tr $TimestampUrl `
        /td SHA256 `
        /d "SOT Exam Guard Agent" `
        $file.FullName

    & $signtool.Source verify /pa $file.FullName | Out-Null
}

Remove-Item $pfxPath -Force -ErrorAction SilentlyContinue
Write-Host "Signing completed."
