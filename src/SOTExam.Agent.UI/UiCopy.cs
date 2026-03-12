namespace SOTExam.Agent.UI;

internal static class UiCopy
{
    internal static class App
    {
        public const string Name = "SOTGuard";
        public const string SystemName = "SOT VDI Gateways";
        public const string BrandSummary = "Local monitor and diagnostics";
        public const string EnterpriseAgent = "Enterprise desktop agent";
        public const string BrandSupport = "Managed local bridge and secure session companion";
        public const string LogsPath = @"C:\ProgramData\SOTExam\logs";
        public const string BridgeUrl = "http://127.0.0.1:17777";
        public const string SupportFlow = "Support flow";
        public const string SecureLocalHandshake = "Secure local handshake";
        public const string AdministrativeInput = "Administrative input";
        public const string SessionControl = "Session control";
    }

    internal static class Actions
    {
        public const string RefreshStatus = "Refresh Status";
        public const string StartService = "Start Service";
        public const string StopService = "Stop Service";
        public const string OpenLogs = "Open Logs";
        public const string OpenLogsFailed = "Could not open the logs folder.";
        public const string HideApp = "Hide App";
        public const string ExitApp = "Exit App";
        public const string Close = "Close";
        public const string ExitConfirmationTitle = "Exit SOTGuard";
        public const string ExitConfirmationBody = "Exit SOTGuard and stop tray monitoring for this session?";
        public const string Cancel = "Cancel";
        public const string Continue = "Continue";
        public const string RunHandshake = "Run Handshake";
    }

    internal static class Dashboard
    {
        public const string ActionRequired = "Action required";
        public const string CurrentImpact = "Current impact";
        public const string MachineDetails = "Machine details";
        public const string MachineDetailsHint = "Key machine and bridge metadata for technicians and proctors.";
        public const string RecommendedOperatorChecks = "Recommended operator checks";
        public const string RecommendedFollowUp = "Recommended follow-up";
        public const string LastCheckedPrefix = "Last checked:";
        public const string IdleSession = "Idle";
        public const string Device = "Device";
        public const string Session = "Session";
        public const string Updated = "Updated";
        public const string Version = "Version";
        public const string Bridge = "Bridge";
        public const string Logs = "Logs";

        public static DashboardStateCopy ResolveState(StatusTone tone, string fallbackDescription)
        {
            return tone switch
            {
                StatusTone.Online => new DashboardStateCopy(
                    "Online",
                    "Local service is online",
                    "SOTGuard is reachable and ready to broker secure local handshakes for SOT VDI Gateways.",
                    "Exam sessions can continue normally. No immediate operator action is required.",
                    RecommendedOperatorChecks,
                    "Keep SOTGuard running in the tray while students continue on the exam website.",
                    [
                        "Leave this window open or hide it to the system tray.",
                        "Use Refresh Status to re-check service connectivity.",
                        "Open Logs only when support requests diagnostics."
                    ]),
                StatusTone.Offline => new DashboardStateCopy(
                    "Offline",
                    "Local service is offline",
                    "The loopback bridge cannot be reached. Please verify that the local Windows service is running.",
                    "The exam website cannot attach to this machine until the local bridge responds again.",
                    ActionRequired,
                    "The exam website starts the secure session automatically. This app is for status checks and local diagnostics.",
                    [
                        "Click Refresh Status to run the connectivity check again.",
                        "Check whether the SOTGuard Windows service is running on this machine.",
                        "Reinstall SOTGuard if the issue persists after the service check."
                    ]),
                _ => new DashboardStateCopy(
                    "Warning",
                    "Local service needs review",
                    fallbackDescription,
                    "SOTGuard is reachable, but the reported runtime state should be reviewed before continuing.",
                    RecommendedFollowUp,
                    "If the warning remains after refresh, capture logs and contact the SOT support team.",
                    [
                        "Click Refresh Status to confirm the warning is still present.",
                        "Review the active session and bridge details below.",
                        "Open Logs and provide diagnostics to support if needed."
                    ])
            };
        }
    }

    internal static class Handshake
    {
        public const string ManualHandshake = "Manual handshake";
        public const string HeroTitle = "Start secure exam session";
        public const string HeroDescription = "Enter the token issued by the exam website. SOTGuard will validate the machine and broker the local handshake.";
        public const string BeforeYouContinue = "Before you continue";
        public const string Checklist = "1. Use the token from the current exam page.\r\n2. Keep the default device name unless support instructs otherwise.\r\n3. Use the production backend URL for normal operation.";
        public const string ConnectionParameters = "Connection parameters";
        public const string ConnectionHint = "Use the exact token from the exam website. Change the backend URL only for approved local testing.";
        public const string JoinToken = "Join token";
        public const string JoinTokenHelp = "Paste the short-lived token issued for this student.";
        public const string DeviceId = "Device ID";
        public const string DeviceIdHelp = "This defaults to the local machine name and normally should not be changed.";
        public const string BackendUrl = "Backend URL";
        public const string BackendUrlHelp = "Production domain expected by the local agent whitelist.";
        public const string JoinTokenPlaceholder = "Paste the website token";
        public const string DevicePlaceholder = "Local machine identifier";
        public const string BackendPlaceholder = "Official backend endpoint";
    }

    internal static class Prompt
    {
        public const string HeroDescription = "Provide the requested value to continue the support or session workflow.";
        public const string ReviewHint = "Review the value before you continue.";
    }

    internal static class Tray
    {
        public const string Initializing = "Initializing local monitor";
        public const string LocalMonitor = "Local monitor";
        public const string OpenDashboard = "Open Dashboard";
        public const string SupportTools = "Support Tools";
        public const string RunManualHandshake = "Run Manual Handshake";
        public const string FinishActiveSession = "Finish Active Session";
        public const string ExitApp = "Exit SOTGuard";
        public const string LocalServiceOnline = "Local service online";
        public const string LocalServiceWarning = "Local service warning";
        public const string LocalServiceOffline = "Local service offline";
        public const string SessionIdle = "Session idle";
        public const string ManualHandshakeCompleted = "Manual handshake completed";
        public const string ManualHandshakeCompletedMessage = "Manual handshake completed successfully.";
        public const string KeyboardLockdownActive = "Keyboard lockdown is now active for the current session.";
        public const string SessionFinished = "Session finished";
        public const string SessionClosed = "The active session has been closed.";
        public const string SessionEndedAndClosing = "The session has ended. SOTGuard will now close.";
        public const string ManualHandshakeTitle = "Manual Handshake";
        public const string FinishSessionTitle = "Finish Session";
        public const string HandshakeFailed = "The manual handshake could not be completed.";
        public const string HandshakeRequestError = "SOTGuard could not submit the manual handshake request.";
        public const string FinishFailed = "The session could not be finished.";
        public const string FinishRequestError = "SOTGuard could not submit the finish request.";
        public const string StartServiceTitle = "Start Local Service";
        public const string StartServiceFailed = "SOTGuard could not start the local service.";
        public const string StartServiceMissing = "SOTGuard Service is not installed on this machine.";
        public const string StartServiceStarted = "SOTGuard Service is running.";
        public const string StartServiceUacDeclined = "Service start needs administrator permission.";
        public const string StopServiceTitle = "Stop Local Service";
        public const string StopServiceFailed = "SOTGuard could not stop the local service.";
        public const string StopServiceStopped = "SOTGuard Service is stopped.";
        public const string StopServiceMissing = "SOTGuard Service is not installed on this machine.";
        public const string StopServiceUacDeclined = "Service stop needs administrator permission.";
    }
}
