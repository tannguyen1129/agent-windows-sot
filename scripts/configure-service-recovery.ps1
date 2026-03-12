param(
    [string]$ServiceName = "SOTExamAgentService",
    [int]$ResetSeconds = 86400,
    [int]$RestartDelayMs = 5000
)

$ErrorActionPreference = "Stop"

if (-not (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue)) {
    throw "Service not found: $ServiceName"
}

Write-Host "Configuring service recovery for $ServiceName ..."
sc.exe failure $ServiceName reset= $ResetSeconds actions= restart/$RestartDelayMs/restart/$RestartDelayMs/restart/$RestartDelayMs | Out-Null
sc.exe failureflag $ServiceName 1 | Out-Null

Write-Host "Service recovery configured."
