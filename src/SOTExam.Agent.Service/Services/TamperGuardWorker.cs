using Microsoft.Extensions.Options;
using SOTExam.Agent.Service.Models;
using System.Security.Cryptography;

namespace SOTExam.Agent.Service.Services;

public sealed class TamperGuardWorker : IHostedService
{
    private readonly AgentOptions _options;
    private readonly ILogger<TamperGuardWorker> _logger;
    private readonly IHostApplicationLifetime _applicationLifetime;

    public TamperGuardWorker(
        IOptions<AgentOptions> options,
        ILogger<TamperGuardWorker> logger,
        IHostApplicationLifetime applicationLifetime)
    {
        _options = options.Value;
        _logger = logger;
        _applicationLifetime = applicationLifetime;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ExpectedBinarySha256))
        {
            _logger.LogInformation("Tamper guard hash is not configured. Skipping binary integrity check.");
            return;
        }

        var exePath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(exePath) || !File.Exists(exePath))
        {
            _logger.LogWarning("Unable to resolve process executable path for tamper guard.");
            return;
        }

        var hash = await ComputeFileSha256Async(exePath, cancellationToken);
        var expected = _options.ExpectedBinarySha256.Trim().ToLowerInvariant();
        if (hash == expected)
        {
            _logger.LogInformation("Tamper guard passed for executable hash.");
            return;
        }

        _logger.LogCritical("Tamper guard failed. expected={ExpectedHash} actual={ActualHash}", expected, hash);
        if (_options.EnforceBinaryIntegrity)
        {
            _logger.LogCritical("EnforceBinaryIntegrity=true. Stopping service.");
            _applicationLifetime.StopApplication();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private static async Task<string> ComputeFileSha256Async(string filePath, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var sha256 = SHA256.Create();
        var hash = await sha256.ComputeHashAsync(stream, cancellationToken);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
