param(
    [string]$TaskName = "SOTExamAgentUI"
)

$ErrorActionPreference = "SilentlyContinue"

schtasks.exe /Delete /TN $TaskName /F | Out-Null
Write-Host "Startup task removed (if existed): $TaskName"
