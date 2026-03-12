param(
    [string]$SetupExePath = "",
    [string]$CertPath = "",
    [switch]$SkipHealthCheck
)

$ErrorActionPreference = "Stop"

function Test-IsAdmin {
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($identity)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Resolve-OrThrow([string]$pathValue, [string]$label) {
    if ([string]::IsNullOrWhiteSpace($pathValue)) {
        throw "$label is required."
    }
    if (-not (Test-Path $pathValue)) {
        throw "$label not found: $pathValue"
    }
    return (Resolve-Path $pathValue).Path
}

if (-not (Test-IsAdmin)) {
    $selfPath = $MyInvocation.MyCommand.Path
    $argParts = @(
        "-NoProfile",
        "-ExecutionPolicy", "Bypass",
        "-File", """$selfPath"""
    )

    if (-not [string]::IsNullOrWhiteSpace($SetupExePath)) {
        $argParts += @("-SetupExePath", """$SetupExePath""")
    }
    if (-not [string]::IsNullOrWhiteSpace($CertPath)) {
        $argParts += @("-CertPath", """$CertPath""")
    }
    if ($SkipHealthCheck) {
        $argParts += "-SkipHealthCheck"
    }

    Start-Process -FilePath "powershell.exe" -Verb RunAs -ArgumentList ($argParts -join " ")
    exit 0
}

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
if ([string]::IsNullOrWhiteSpace($SetupExePath)) {
    $SetupExePath = Join-Path $scriptDir "SOTGuard.Setup.win-x64.exe"
}
if ([string]::IsNullOrWhiteSpace($CertPath)) {
    $CertPath = Join-Path $scriptDir "codesign-dev.cer"
}

$setupFullPath = Resolve-OrThrow $SetupExePath "Setup EXE"
$certFullPath = Resolve-OrThrow $CertPath "Certificate"

Write-Host "Importing certificate to LocalMachine stores..."
Import-Certificate -FilePath $certFullPath -CertStoreLocation "Cert:\LocalMachine\Root" | Out-Null
Import-Certificate -FilePath $certFullPath -CertStoreLocation "Cert:\LocalMachine\TrustedPublisher" | Out-Null

Write-Host "Installing setup package..."
$setupProcess = Start-Process -FilePath $setupFullPath -Wait -PassThru
if ($setupProcess.ExitCode -ne 0) {
    throw "Setup failed with exit code $($setupProcess.ExitCode)."
}

$serviceName = "SOTExamAgentService"
if (Get-Service -Name $serviceName -ErrorAction SilentlyContinue) {
    Start-Service -Name $serviceName -ErrorAction SilentlyContinue
}

$taskName = "SOTExamAgentUI"
if (Get-ScheduledTask -TaskName $taskName -ErrorAction SilentlyContinue) {
    Start-ScheduledTask -TaskName $taskName -ErrorAction SilentlyContinue
}

if (-not $SkipHealthCheck) {
    $healthOk = $false
    for ($i = 0; $i -lt 10; $i++) {
        Start-Sleep -Seconds 2
        try {
            $health = Invoke-RestMethod "http://127.0.0.1:17777/health" -TimeoutSec 3
            if ($health.ok -eq $true) {
                $healthOk = $true
                break
            }
        } catch {
            # Keep retrying until timeout.
        }
    }

    if (-not $healthOk) {
        throw "Installation completed but health check failed on http://127.0.0.1:17777/health."
    }
}

Write-Host "Bootstrap install completed successfully."
