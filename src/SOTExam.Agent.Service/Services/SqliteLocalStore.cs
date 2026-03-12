using Microsoft.Data.Sqlite;
using SOTExam.Agent.Service.Models;

namespace SOTExam.Agent.Service.Services;

public sealed class SqliteLocalStore : ILocalStore
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly ILogger<SqliteLocalStore> _logger;
    private string? _connectionString;

    public SqliteLocalStore(ILogger<SqliteLocalStore> logger)
    {
        _logger = logger;
    }

    public async Task InitializeAsync(AgentOptions options, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var dbPath = options.LocalDbPath;
            var dir = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrWhiteSpace(dir))
            {
                Directory.CreateDirectory(dir);
            }

            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = dbPath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Cache = SqliteCacheMode.Shared
            }.ToString();

            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            var sql = """
                      CREATE TABLE IF NOT EXISTS agent_config (
                        id INTEGER PRIMARY KEY CHECK (id = 1),
                        backend_url TEXT,
                        agent_id TEXT NOT NULL,
                        encrypted_secret TEXT,
                        created_at TEXT NOT NULL,
                        updated_at TEXT NOT NULL
                      );

                      CREATE TABLE IF NOT EXISTS exam_session_local (
                        exam_session_id TEXT PRIMARY KEY,
                        exam_id TEXT,
                        user_id TEXT,
                        status TEXT NOT NULL,
                        device_id TEXT NOT NULL,
                        backend_base_url TEXT NOT NULL,
                        started_at TEXT NOT NULL,
                        ended_at TEXT
                      );

                      CREATE TABLE IF NOT EXISTS queued_events (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        event_type TEXT NOT NULL,
                        payload_json TEXT NOT NULL,
                        retry_count INTEGER NOT NULL DEFAULT 0,
                        next_retry_at TEXT NOT NULL,
                        created_at TEXT NOT NULL
                      );

                      CREATE TABLE IF NOT EXISTS policy_cache (
                        id INTEGER PRIMARY KEY CHECK (id = 1),
                        policy_version TEXT NOT NULL,
                        policy_json TEXT NOT NULL,
                        fetched_at TEXT NOT NULL
                      );
                      """;
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync(cancellationToken);

            _logger.LogInformation("SQLite store initialized: {DbPath}", dbPath);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task UpsertActiveSessionAsync(ActiveSession session, CancellationToken cancellationToken)
    {
        var sql = """
                  INSERT INTO exam_session_local (
                    exam_session_id, exam_id, user_id, status, device_id, backend_base_url, started_at, ended_at
                  ) VALUES (
                    $examSessionId, NULL, NULL, 'running', $deviceId, $backendBaseUrl, $startedAt, NULL
                  )
                  ON CONFLICT(exam_session_id) DO UPDATE SET
                    status = 'running',
                    device_id = excluded.device_id,
                    backend_base_url = excluded.backend_base_url,
                    ended_at = NULL;
                  """;
        await ExecuteAsync(sql, command =>
        {
            command.Parameters.AddWithValue("$examSessionId", session.ExamSessionId);
            command.Parameters.AddWithValue("$deviceId", session.DeviceId);
            command.Parameters.AddWithValue("$backendBaseUrl", session.BackendBaseUrl);
            command.Parameters.AddWithValue("$startedAt", DateTimeOffset.UtcNow.ToString("O"));
        }, cancellationToken);
    }

    public async Task<ActiveSession?> GetLatestActiveSessionAsync(CancellationToken cancellationToken)
    {
        var connection = await OpenAsync(cancellationToken);
        await using (connection)
        {
            const string sql = """
                               SELECT exam_session_id, device_id, backend_base_url
                               FROM exam_session_local
                               WHERE status = 'running'
                               ORDER BY started_at DESC
                               LIMIT 1;
                               """;
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new ActiveSession(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2));
        }
    }

    public Task MarkSessionFinishedAsync(string examSessionId, CancellationToken cancellationToken)
    {
        const string sql = """
                           UPDATE exam_session_local
                           SET status = 'finished', ended_at = $endedAt
                           WHERE exam_session_id = $examSessionId;
                           """;
        return ExecuteAsync(sql, command =>
        {
            command.Parameters.AddWithValue("$examSessionId", examSessionId);
            command.Parameters.AddWithValue("$endedAt", DateTimeOffset.UtcNow.ToString("O"));
        }, cancellationToken);
    }

    public Task EnqueueEventAsync(string eventType, string payloadJson, DateTimeOffset nextRetryAt, CancellationToken cancellationToken)
    {
        const string sql = """
                           INSERT INTO queued_events (event_type, payload_json, retry_count, next_retry_at, created_at)
                           VALUES ($eventType, $payloadJson, 0, $nextRetryAt, $createdAt);
                           """;
        return ExecuteAsync(sql, command =>
        {
            command.Parameters.AddWithValue("$eventType", eventType);
            command.Parameters.AddWithValue("$payloadJson", payloadJson);
            command.Parameters.AddWithValue("$nextRetryAt", nextRetryAt.ToString("O"));
            command.Parameters.AddWithValue("$createdAt", DateTimeOffset.UtcNow.ToString("O"));
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<QueuedEventItem>> GetDueEventsAsync(string eventType, int limit, DateTimeOffset nowUtc, CancellationToken cancellationToken)
    {
        var connection = await OpenAsync(cancellationToken);
        await using (connection)
        {
            const string sql = """
                               SELECT id, event_type, payload_json, retry_count, next_retry_at
                               FROM queued_events
                               WHERE event_type = $eventType
                                 AND next_retry_at <= $nowUtc
                               ORDER BY next_retry_at ASC
                               LIMIT $limit;
                               """;

            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("$eventType", eventType);
            command.Parameters.AddWithValue("$nowUtc", nowUtc.ToString("O"));
            command.Parameters.AddWithValue("$limit", limit);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var list = new List<QueuedEventItem>();
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(new QueuedEventItem(
                    reader.GetInt64(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetInt32(3),
                    DateTimeOffset.Parse(reader.GetString(4))));
            }

            return list;
        }
    }

    public Task DeleteQueuedEventAsync(long id, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM queued_events WHERE id = $id;";
        return ExecuteAsync(sql, command => command.Parameters.AddWithValue("$id", id), cancellationToken);
    }

    public Task RescheduleQueuedEventAsync(long id, int retryCount, DateTimeOffset nextRetryAt, CancellationToken cancellationToken)
    {
        const string sql = """
                           UPDATE queued_events
                           SET retry_count = $retryCount, next_retry_at = $nextRetryAt
                           WHERE id = $id;
                           """;
        return ExecuteAsync(sql, command =>
        {
            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$retryCount", retryCount);
            command.Parameters.AddWithValue("$nextRetryAt", nextRetryAt.ToString("O"));
        }, cancellationToken);
    }

    public Task SavePolicyCacheAsync(CachedPolicyRecord policyRecord, CancellationToken cancellationToken)
    {
        const string sql = """
                           INSERT INTO policy_cache (id, policy_version, policy_json, fetched_at)
                           VALUES (1, $policyVersion, $policyJson, $fetchedAt)
                           ON CONFLICT(id) DO UPDATE SET
                               policy_version = excluded.policy_version,
                               policy_json = excluded.policy_json,
                               fetched_at = excluded.fetched_at;
                           """;
        return ExecuteAsync(sql, command =>
        {
            command.Parameters.AddWithValue("$policyVersion", policyRecord.PolicyVersion);
            command.Parameters.AddWithValue("$policyJson", policyRecord.PolicyJson);
            command.Parameters.AddWithValue("$fetchedAt", policyRecord.FetchedAtUtc.ToString("O"));
        }, cancellationToken);
    }

    public async Task<CachedPolicyRecord?> GetPolicyCacheAsync(CancellationToken cancellationToken)
    {
        var connection = await OpenAsync(cancellationToken);
        await using (connection)
        {
            const string sql = """
                               SELECT policy_version, policy_json, fetched_at
                               FROM policy_cache
                               WHERE id = 1;
                               """;
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new CachedPolicyRecord(
                reader.GetString(0),
                reader.GetString(1),
                DateTimeOffset.Parse(reader.GetString(2)));
        }
    }

    private async Task ExecuteAsync(string sql, Action<SqliteCommand> bind, CancellationToken cancellationToken)
    {
        var connection = await OpenAsync(cancellationToken);
        await using (connection)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            bind(command);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task<SqliteConnection> OpenAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            throw new InvalidOperationException("Local store is not initialized.");
        }

        var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
