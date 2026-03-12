param(
    [string]$TaskName = "SOTExamAgentUI",
    [string]$UiExePath = ""
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($UiExePath)) {
    throw "UiExePath is required."
}

if (-not (Test-Path $UiExePath)) {
    throw "UI executable not found: $UiExePath"
}

$currentUser = "$env:USERDOMAIN\$env:USERNAME"
Write-Host "Registering startup task '$TaskName' for user '$currentUser' ..."

# Prefer ScheduledTasks cmdlets to avoid native-command stderr behavior.
$existingTask = Get-ScheduledTask -TaskName $TaskName -ErrorAction SilentlyContinue
if ($null -ne $existingTask) {
    Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false | Out-Null
}

$action = New-ScheduledTaskAction -Execute $UiExePath
$trigger = New-ScheduledTaskTrigger -AtLogOn -User $currentUser
$principal = New-ScheduledTaskPrincipal -UserId $currentUser -LogonType Interactive -RunLevel Limited
$settings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -StartWhenAvailable

Register-ScheduledTask `
    -TaskName $TaskName `
    -Action $action `
    -Trigger $trigger `
    -Principal $principal `
    -Settings $settings `
    -Force | Out-Null

Write-Host "Startup task registered."
