# SOTGuard - Production Baseline

This repo contains a production baseline for SOTGuard on Windows:

1. Windows Service core
2. Local Bridge API bound to `127.0.0.1:17777`
3. Handshake/heartbeat/finish integration to gateway
4. Secret storage with DPAPI (LocalMachine)
5. Local SQLite for session recovery + offline queue
6. Policy evaluation before and during exam
7. Rolling file logs (Serilog)
8. Runtime policy watchdog + basic anti-tamper hash check
9. WinForms tray UI for health/handshake/finish actions
10. Backend policy sync + local policy cache recovery

## 1. Project structure

- `src/SOTExam.Agent.Service`: main service and local bridge API
- `src/SOTExam.Agent.UI`: WinForms tray app
- `mock-gateway/MockGateway`: local backend mock for E2E testing
- `scripts/install-service.ps1`: publish + install Windows service
- `scripts/uninstall-service.ps1`: uninstall service
- `scripts/test-e2e.ps1`: one-command local E2E test
- `scripts/build-release.ps1`: build versioned release bundle + sha256 + manifest
- `scripts/build-msi.ps1`: build MSI from release bundle
- `scripts/build-setup.ps1`: build one-click `Setup.exe` bootstrapper from MSI
- `scripts/build-public-release.ps1`: one-command minimal public package (`Setup.exe` only)
- `scripts/build-temporary-distribution.ps1`: build temporary public kit (setup + cert + bootstrap installer)
- `scripts/sign-artifacts.ps1`: sign exe/dll/msi using `signtool` (if secrets provided)
- `scripts/create-dev-codesign-cert.ps1`: create local dev `.pfx` certificate
- `scripts/sign-local-dev.ps1`: sign local release artifacts with dev cert

## 2. Prerequisites

1. Windows 10/11
2. .NET 8 SDK
3. PowerShell with Administrator rights for service install

## 3. Main local API

1. `GET /health`
2. `POST /api/v1/handshake`
3. `POST /api/v1/finish`
4. `GET /api/v1/runtime-state`

Handshake input:

```json
{
  "joinIntentToken": "token",
  "deviceId": "PC-001",
  "backendBaseUrl": "https://gateway.example.com"
}
```

## 4. Security baseline implemented

1. Backend URL whitelist enforcement
2. HTTPS required for backend URL
3. HMAC-SHA256 signature with nonce + timestamp
4. Secret never returned from local API
5. DPAPI secret at rest
6. Loopback-only local API bind
7. CORS restricted to configured origins
8. Audit-ready local logs
9. Optional executable hash verification at startup
10. Runtime policy can be refreshed from backend and persisted to SQLite cache

## 5. Local persistence (SQLite)

1. `exam_session_local`
2. `queued_events`
3. `policy_cache`
4. `agent_config`

Default DB path: `C:\ProgramData\SOTExam\agent.db`

## 6. Configuration

Edit:

- `src/SOTExam.Agent.Service/appsettings.json`
- `src/SOTExam.Agent.Service/appsettings.Development.json`

Important `Agent` keys:

1. `AgentKey`
2. `InitialSharedSecret`
3. `AllowedBackendBaseUrls`
4. `AllowedFrontendOrigins`
5. `LocalDbPath`
6. `LogFilePath`
7. `Policy`
8. `ExpectedBinarySha256`
9. `EnforceBinaryIntegrity`
10. `Policy.EnforceAllowedProcesses`
11. `Policy.KillNonAllowlistedProcesses`
12. `Policy.AllowedProcessExclusions`
13. `Policy.CriticalProcesses`
14. `EnablePolicySync`
15. `PolicySyncIntervalSec`

## 7. Run locally

Service:

```powershell
& "C:\Program Files\dotnet\dotnet.exe" run --project .\src\SOTExam.Agent.Service\SOTExam.Agent.Service.csproj
```

Tray UI:

```powershell
& "C:\Program Files\dotnet\dotnet.exe" run --project .\src\SOTExam.Agent.UI\SOTExam.Agent.UI.csproj
```

## 8. One-command E2E test

```powershell
.\scripts\test-e2e.ps1
```

This starts mock gateway + service, runs handshake, runs finish, then shuts down both.

## 9. Install as Windows service

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\scripts\install-service.ps1
```

Uninstall:

```powershell
.\scripts\uninstall-service.ps1
```

## 10. Build release bundle

```powershell
.\scripts\build-release.ps1 -Configuration Release -Runtime win-x64
```

Output:

1. `release/<version>/sot-exam-agent-<version>-win-x64.zip`
2. `.sha256` checksum file
3. `manifest.json`

Build MSI from bundle:

```powershell
.\scripts\build-msi.ps1 -Version 2026.03.09.0207 -BundleDir .\release\2026.03.09.0207\bundle
```

Build one-click setup EXE from MSI:

```powershell
.\scripts\build-setup.ps1 -Version 2026.03.09.0207
```

Output:

1. `release/<version>/SOTGuard.Setup.<version>.win-x64.exe`
2. `.sha256` checksum file

Build minimal public package (recommended for now):

```powershell
.\scripts\build-public-release.ps1 -Version 2026.03.09.0207
```

Default behavior of `build-public-release.ps1` is self-contained packaging, so target machines do not need preinstalled .NET runtime.

Output:

1. `release/<version>/public/`
2. `release/<version>/public-installer-<version>.zip`
3. `.sha256` checksum file

Create local dev code-sign certificate:

```powershell
.\scripts\create-dev-codesign-cert.ps1 -OutputDir .\.certs -Password "SOT_DevCert_2026!"
```

Sign local release artifacts:

```powershell
.\scripts\sign-local-dev.ps1 -TargetRoot .\release -PfxPath .\.certs\codesign-dev.pfx -Password "SOT_DevCert_2026!"
```

## 11. Remaining gaps

1. Full OS-level hotkey interception is not implemented yet
2. Clipboard/hotkey/app controls are best-effort only
3. MSI framework is ready; production hardening for installer UX and rollback policies is still pending
4. Integration coverage is improved (store/queue), but worker-level fault-injection tests are still needed

## 12. CI

GitHub Actions workflow added at:

- `.github/workflows/ci.yml`
- `.github/workflows/release.yml`

It runs on Windows:

1. Build service
2. Build tray UI
3. Run xUnit tests
4. Run local E2E script
5. Publish service/UI artifacts
6. Build versioned release bundle (release workflow)
7. Build MSI installer (release workflow)
8. Optional code signing if secrets are configured
