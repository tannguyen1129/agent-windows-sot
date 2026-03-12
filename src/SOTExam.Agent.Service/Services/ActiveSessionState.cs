namespace SOTExam.Agent.Service.Services;

public sealed class ActiveSessionState
{
    private readonly object _sync = new();
    private ActiveSession? _current;

    public ActiveSession? Current
    {
        get
        {
            lock (_sync)
            {
                return _current;
            }
        }
    }

    public void Update(ActiveSession session)
    {
        lock (_sync)
        {
            _current = session;
        }
    }

    public void Clear()
    {
        lock (_sync)
        {
            _current = null;
        }
    }
}

public sealed record ActiveSession(string ExamSessionId, string DeviceId, string BackendBaseUrl);
