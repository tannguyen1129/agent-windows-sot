param(
    [string]$Subject = "CN=SOT Exam Guard Dev",
    [string]$OutputDir = ".\\.certs",
    [string]$PfxFileName = "codesign-dev.pfx",
    [string]$CerFileName = "codesign-dev.cer",
    [string]$Password = "ChangeMe_DevOnly_123!",
    [int]$ValidYears = 2,
    [switch]$TrustLocalMachine = $false
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null
}

$cert = New-SelfSignedCertificate `
    -Type CodeSigningCert `
    -Subject $Subject `
    -Provider "Microsoft Software Key Storage Provider" `
    -KeyExportPolicy Exportable `
    -KeyAlgorithm RSA `
    -KeyLength 3072 `
    -HashAlgorithm SHA256 `
    -CertStoreLocation "Cert:\CurrentUser\My" `
    -NotAfter (Get-Date).AddYears($ValidYears)

$pwd = ConvertTo-SecureString $Password -AsPlainText -Force
$pfxPath = Join-Path $OutputDir $PfxFileName
$cerPath = Join-Path $OutputDir $CerFileName

Export-PfxCertificate -Cert $cert -FilePath $pfxPath -Password $pwd | Out-Null
Export-Certificate -Cert $cert -FilePath $cerPath | Out-Null

Import-Certificate -FilePath $cerPath -CertStoreLocation "Cert:\CurrentUser\TrustedPublisher" | Out-Null
Import-Certificate -FilePath $cerPath -CertStoreLocation "Cert:\CurrentUser\Root" | Out-Null

if ($TrustLocalMachine) {
    Import-Certificate -FilePath $cerPath -CertStoreLocation "Cert:\LocalMachine\TrustedPublisher" | Out-Null
    Import-Certificate -FilePath $cerPath -CertStoreLocation "Cert:\LocalMachine\Root" | Out-Null
}

Write-Host "Dev code-sign cert created:"
Write-Host " - PFX: $pfxPath"
Write-Host " - CER: $cerPath"
Write-Host "Password: $Password"
