param(
    [string]$DotnetPath = "C:\Program Files\dotnet\dotnet.exe"
)

$ErrorActionPreference = "Stop"
if (-not (Test-Path $DotnetPath)) {
    $DotnetPath = "dotnet"
}

$root = Split-Path -Parent $PSScriptRoot
$mockProj = Join-Path $root "mock-gateway\MockGateway\MockGateway.csproj"
$agentProj = Join-Path $root "src\SOTExam.Agent.Service\SOTExam.Agent.Service.csproj"
$certPath = Join-Path $root "mock-gateway\devcert.pfx"
$certPassword = "pass123!"

& $DotnetPath dev-certs https -ep $certPath -p $certPassword | Out-Null

$mockCmd = "set ASPNETCORE_Kestrel__Certificates__Default__Path=$certPath&& set ASPNETCORE_Kestrel__Certificates__Default__Password=$certPassword&& set ASPNETCORE_ENVIRONMENT=Development&& `"$DotnetPath`" run --project `"$mockProj`" --urls https://localhost:5001"
$agentCmd = "set ASPNETCORE_ENVIRONMENT=Development&& `"$DotnetPath`" run --project `"$agentProj`""

$mock = Start-Process -FilePath "cmd.exe" -ArgumentList "/c", $mockCmd -PassThru -WorkingDirectory $root -WindowStyle Hidden
$agent = Start-Process -FilePath "cmd.exe" -ArgumentList "/c", $agentCmd -PassThru -WorkingDirectory $root -WindowStyle Hidden

try {
    Start-Sleep -Seconds 8
    $mockHealth = curl.exe -k -s https://localhost:5001/health | ConvertFrom-Json
    $agentHealth = Invoke-RestMethod -Method Get -Uri "http://127.0.0.1:17777/health"

    if (-not $mockHealth.ok -or -not $agentHealth.ok) {
        throw "Health check failed."
    }

    $handshakePayload = @{
        joinIntentToken = "join-token-prod-test-001"
        deviceId = "PC-PROD-001"
        backendBaseUrl = "https://localhost:5001"
    } | ConvertTo-Json

    $handshake = Invoke-RestMethod `
        -Method Post `
        -Uri "http://127.0.0.1:17777/api/v1/handshake" `
        -ContentType "application/json" `
        -Body $handshakePayload

    $finishPayload = @{
        examId = "exam-001"
        examSessionId = $handshake.backendSession.examSessionId
        reason = "script-e2e"
    } | ConvertTo-Json

    $finish = Invoke-RestMethod `
        -Method Post `
        -Uri "http://127.0.0.1:17777/api/v1/finish" `
        -ContentType "application/json" `
        -Body $finishPayload

    [pscustomobject]@{
        handshakeOk = $true
        finishOk = $finish.ok
        examSessionId = $handshake.backendSession.examSessionId
        postureViolations = ($handshake.posture.violations -join ",")
    } | Format-List
}
finally {
    foreach ($procId in @($mock.Id, $agent.Id)) {
        try { Stop-Process -Id $procId -Force -ErrorAction Stop } catch {}
    }
}
