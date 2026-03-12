namespace SOTExam.Agent.Service.Models;

public sealed class AgentOptions
{
    public const string SectionName = "Agent";

    public string AgentId { get; set; } = "agent-local-dev";
    public string AgentKey { get; set; } = "replace-with-agent-key";
    public string SecretFilePath { get; set; } = @"C:\ProgramData\SOTExam\agent-secret.bin";
    public string LocalDbPath { get; set; } = @"C:\ProgramData\SOTExam\agent.db";
    public string LogFilePath { get; set; } = @"C:\ProgramData\SOTExam\logs\agent-.json";
    public string? InitialSharedSecret { get; set; }
    public string? ExpectedBinarySha256 { get; set; }
    public bool EnforceBinaryIntegrity { get; set; } = false;
    public int HeartbeatIntervalSec { get; set; } = 15;
    public bool EnablePolicySync { get; set; } = true;
    public int PolicySyncIntervalSec { get; set; } = 30;
    public int MaxClockSkewSec { get; set; } = 60;
    public int EventFlushBatchSize { get; set; } = 20;
    public List<string> AllowedBackendBaseUrls { get; set; } = [];
    public List<string> AllowedFrontendOrigins { get; set; } = [];
    public List<string> BlockedProcesses { get; set; } = ["TeamViewer", "AnyDesk", "obs64", "x64dbg"];
    public PolicySettings Policy { get; set; } = new();

    public bool IsBackendAllowed(string backendBaseUrl)
    {
        if (AllowedBackendBaseUrls.Count == 0)
        {
            return false;
        }

        return AllowedBackendBaseUrls.Any(allowed =>
            string.Equals(
                allowed.TrimEnd('/'),
                backendBaseUrl.TrimEnd('/'),
                StringComparison.OrdinalIgnoreCase));
    }

    public bool IsOriginAllowed(string origin)
    {
        if (AllowedFrontendOrigins.Count == 0)
        {
            return false;
        }

        return AllowedFrontendOrigins.Any(allowed => string.Equals(allowed, origin, StringComparison.OrdinalIgnoreCase));
    }
}
