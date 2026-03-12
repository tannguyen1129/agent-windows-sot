using Microsoft.Extensions.Logging.Abstractions;
using SOTExam.Agent.Service.Models;
using SOTExam.Agent.Service.Services;
using Xunit;

namespace SOTExam.Agent.Service.Tests;

public sealed class SqliteLocalStoreTests
{
    [Fact]
    public async Task SessionLifecycle_CanPersistAndRecoverRunningSession()
    {
        var dbPath = GetTempDbPath();
        var options = new AgentOptions { LocalDbPath = dbPath };
        var store = new SqliteLocalStore(new NullLogger<SqliteLocalStore>());

        await store.InitializeAsync(options, CancellationToken.None);
        await store.UpsertActiveSessionAsync(
            new ActiveSession("sess-001", "device-001", "https://localhost:5001"),
            CancellationToken.None);

        var recovered = await store.GetLatestActiveSessionAsync(CancellationToken.None);
        Assert.NotNull(recovered);
        Assert.Equal("sess-001", recovered!.ExamSessionId);

        await store.MarkSessionFinishedAsync("sess-001", CancellationToken.None);
        var afterFinish = await store.GetLatestActiveSessionAsync(CancellationToken.None);
        Assert.Null(afterFinish);
    }

    [Fact]
    public async Task QueueLifecycle_CanEnqueueRescheduleAndDelete()
    {
        var dbPath = GetTempDbPath();
        var options = new AgentOptions { LocalDbPath = dbPath };
        var store = new SqliteLocalStore(new NullLogger<SqliteLocalStore>());

        await store.InitializeAsync(options, CancellationToken.None);
        await store.EnqueueEventAsync("heartbeat", "{\"ok\":true}", DateTimeOffset.UtcNow.AddSeconds(-1), CancellationToken.None);

        var due = await store.GetDueEventsAsync("heartbeat", 10, DateTimeOffset.UtcNow, CancellationToken.None);
        Assert.Single(due);

        var item = due[0];
        await store.RescheduleQueuedEventAsync(item.Id, item.RetryCount + 1, DateTimeOffset.UtcNow.AddMinutes(1), CancellationToken.None);
        var immediate = await store.GetDueEventsAsync("heartbeat", 10, DateTimeOffset.UtcNow, CancellationToken.None);
        Assert.Empty(immediate);

        await store.DeleteQueuedEventAsync(item.Id, CancellationToken.None);
        var afterDelete = await store.GetDueEventsAsync("heartbeat", 10, DateTimeOffset.UtcNow.AddHours(1), CancellationToken.None);
        Assert.Empty(afterDelete);
    }

    [Fact]
    public async Task PolicyCache_CanSaveAndLoad()
    {
        var dbPath = GetTempDbPath();
        var options = new AgentOptions { LocalDbPath = dbPath };
        var store = new SqliteLocalStore(new NullLogger<SqliteLocalStore>());

        await store.InitializeAsync(options, CancellationToken.None);
        var expected = new CachedPolicyRecord("v42", "{\"disableHotkeys\":true}", DateTimeOffset.UtcNow);
        await store.SavePolicyCacheAsync(expected, CancellationToken.None);

        var loaded = await store.GetPolicyCacheAsync(CancellationToken.None);
        Assert.NotNull(loaded);
        Assert.Equal("v42", loaded!.PolicyVersion);
        Assert.Contains("disableHotkeys", loaded.PolicyJson);
    }

    private static string GetTempDbPath()
    {
        var dir = Path.Combine(Path.GetTempPath(), "sot-agent-tests");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, $"agent-{Guid.NewGuid():N}.db");
    }
}
