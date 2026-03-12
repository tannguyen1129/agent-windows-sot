using System.Security.Cryptography;
using System.Text;
using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public sealed class DpapiSecretStore : IDpapiSecretStore
{
    private readonly ILogger<DpapiSecretStore> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public DpapiSecretStore(ILogger<DpapiSecretStore> logger)
    {
        _logger = logger;
    }

    public async Task<string?> GetOrInitializeSecretAsync(AgentOptions options, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (File.Exists(options.SecretFilePath))
            {
                var encryptedBytes = await File.ReadAllBytesAsync(options.SecretFilePath, cancellationToken);
                var plainBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.LocalMachine);
                return Encoding.UTF8.GetString(plainBytes);
            }

            if (string.IsNullOrWhiteSpace(options.InitialSharedSecret))
            {
                _logger.LogError("Secret file not found and Agent:InitialSharedSecret is empty.");
                return null;
            }

            var targetDir = Path.GetDirectoryName(options.SecretFilePath);
            if (!string.IsNullOrWhiteSpace(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            var plain = Encoding.UTF8.GetBytes(options.InitialSharedSecret);
            var protectedBytes = ProtectedData.Protect(plain, null, DataProtectionScope.LocalMachine);
            await File.WriteAllBytesAsync(options.SecretFilePath, protectedBytes, cancellationToken);
            _logger.LogInformation("Provisioned secret to DPAPI file path: {SecretFilePath}", options.SecretFilePath);
            return options.InitialSharedSecret;
        }
        finally
        {
            _gate.Release();
        }
    }
}
