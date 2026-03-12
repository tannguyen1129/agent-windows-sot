param(
    [string]$ServiceName = "SOTExamAgentService",
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained = $false,
    [switch]$RegisterUiStartup = $true,
    [switch]$RequireSignedBinaries = $false,
    [string]$PfxPath = "",
    [string]$PfxPassword = ""
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$dotnet = "C:\Program Files\dotnet\dotnet.exe"
if (-not (Test-Path $dotnet)) {
    $dotnet = "dotnet"
}

$serviceProject = Join-Path $root "src\SOTExam.Agent.Service\SOTExam.Agent.Service.csproj"
$uiProject = Join-Path $root "src\SOTExam.Agent.UI\SOTExam.Agent.UI.csproj"
$publishRoot = Join-Path $root "publish"
$serviceDir = Join-Path $publishRoot "service"
$uiDir = Join-Path $publishRoot "ui"
$serviceExe = Join-Path $serviceDir "SOTExam.Agent.Service.exe"
$uiExe = Join-Path $uiDir "SOTExam.Agent.UI.exe"

Write-Host "Publishing service..."
& $dotnet publish $serviceProject -c $Configuration -r $Runtime --self-contained:$SelfContained -o $serviceDir

Write-Host "Publishing tray UI..."
& $dotnet publish $uiProject -c $Configuration -r $Runtime --self-contained:$SelfContained -o $uiDir

if (-not (Test-Path $serviceExe)) {
    throw "Service executable not found after publish: $serviceExe"
}

if (-not [string]::IsNullOrWhiteSpace($PfxPath)) {
    if ([string]::IsNullOrWhiteSpace($PfxPassword)) {
        throw "PfxPassword is required when PfxPath is provided."
    }
    & (Join-Path $PSScriptRoot "sign-local-dev.ps1") -TargetRoot $publishRoot -PfxPath $PfxPath -Password $PfxPassword
}

if ($RequireSignedBinaries) {
    & (Join-Path $PSScriptRoot "verify-signatures.ps1") -TargetRoot $publishRoot -RequireSigned
}

if (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue) {
    Write-Host "Service exists, replacing..."
    sc.exe stop $ServiceName | Out-Null
    Start-Sleep -Seconds 2
    sc.exe delete $ServiceName | Out-Null
    Start-Sleep -Seconds 2
}

Write-Host "Creating service: $ServiceName"
& sc.exe create $ServiceName binPath= "`"$serviceExe`"" start= auto
if ($LASTEXITCODE -ne 0) {
    throw "Failed to create service '$ServiceName'."
}
& sc.exe description $ServiceName "SOTGuard Service"

& (Join-Path $PSScriptRoot "configure-service-recovery.ps1") -ServiceName $ServiceName

if ($RegisterUiStartup -and (Test-Path $uiExe)) {
    & (Join-Path $PSScriptRoot "register-ui-startup.ps1") -UiExePath $uiExe
}

& sc.exe start $ServiceName
Write-Host "Installation completed."
