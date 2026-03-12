param(
    [string]$TargetRoot = ".\\release",
    [string]$PfxPath = ".\\.certs\\codesign-dev.pfx",
    [string]$Password = "ChangeMe_DevOnly_123!",
    [string]$TimestampUrl = "http://timestamp.digicert.com"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $TargetRoot)) {
    throw "TargetRoot not found: $TargetRoot"
}
if (-not (Test-Path $PfxPath)) {
    throw "PFX not found: $PfxPath"
}

$signtool = Get-Command signtool.exe -ErrorAction SilentlyContinue
$useSigntool = $null -ne $signtool
$cert = $null
if (-not $useSigntool) {
    $pwd = ConvertTo-SecureString $Password -AsPlainText -Force
    $imported = Import-PfxCertificate -FilePath $PfxPath -CertStoreLocation "Cert:\CurrentUser\My" -Password $pwd
    if (-not $imported) {
        throw "Unable to import PFX certificate for PowerShell signing fallback."
    }
    $cert = $imported | Select-Object -First 1
}

$files = Get-ChildItem -Path $TargetRoot -Recurse -File | Where-Object {
    $_.Extension -in ".exe", ".dll", ".msi"
}

foreach ($file in $files) {
    $isBundleSetupExe = $file.Extension -eq ".exe" -and $file.Name -like "*.Setup.*.exe"

    if ($useSigntool) {
        & $signtool.Source sign `
            /fd SHA256 `
            /f $PfxPath `
            /p $Password `
            /tr $TimestampUrl `
            /td SHA256 `
            /d "SOT Exam Guard Agent (Dev)" `
            $file.FullName | Out-Null

        & $signtool.Source verify /pa $file.FullName | Out-Null
    }
    else {
        if ($isBundleSetupExe) {
            Write-Warning "Skipping bundle setup EXE for PowerShell signing fallback: $($file.FullName)"
            continue
        }

        $sig = Set-AuthenticodeSignature -FilePath $file.FullName -Certificate $cert -TimestampServer $TimestampUrl
        if ($sig.Status -notin @("Valid", "UnknownError")) {
            throw "Failed to sign $($file.FullName). Status=$($sig.Status)"
        }
    }
}

Write-Host "Local dev signing complete for $($files.Count) files."
