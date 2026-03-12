param(
    [string]$ServiceName = "SOTExamAgentService",
    [switch]$RemovePublishedFiles = $false
)

$ErrorActionPreference = "SilentlyContinue"

& (Join-Path $PSScriptRoot "unregister-ui-startup.ps1")

if (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue) {
    sc.exe stop $ServiceName | Out-Null
    Start-Sleep -Seconds 2
    sc.exe delete $ServiceName | Out-Null
    Write-Host "Service removed: $ServiceName"
}
else {
    Write-Host "Service not found: $ServiceName"
}

if ($RemovePublishedFiles) {
    $root = Split-Path -Parent $PSScriptRoot
    $publishDir = Join-Path $root "publish"
    Remove-Item -Path $publishDir -Recurse -Force -ErrorAction SilentlyContinue
    Write-Host "Removed publish directory: $publishDir"
}
