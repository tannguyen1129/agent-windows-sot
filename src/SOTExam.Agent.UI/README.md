# SOTExam.Agent.UI

Tray UI đã được dựng bằng WinForms (`net8.0-windows`) với chức năng:

1. Theo dõi trạng thái service qua `GET /health` mỗi 5 giây.
2. Trigger handshake qua form nhập liệu (`POST /api/v1/handshake`).
3. Trigger finish session (`POST /api/v1/finish`).
4. Hiển thị trạng thái qua tray tooltip + balloon.
5. Global hotkey blocker (Alt+Tab, Win, Ctrl+Esc, PrintScreen) khi service báo `DisableHotkeys=true` và session active.

Chạy local:

```powershell
& "C:\Program Files\dotnet\dotnet.exe" run --project .\src\SOTExam.Agent.UI\SOTExam.Agent.UI.csproj
```
