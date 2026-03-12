using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public interface IDpapiSecretStore
{
    Task<string?> GetOrInitializeSecretAsync(AgentOptions options, CancellationToken cancellationToken);
}
