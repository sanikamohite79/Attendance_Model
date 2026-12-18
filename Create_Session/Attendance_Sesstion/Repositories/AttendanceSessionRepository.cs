using AttendanceAPI.Models;
using AttendanceAPI.Helpers;

namespace AttendanceAPI.Repositories;

public class AttendanceSessionRepository
{
    private readonly JsonFileHelper _jsonHelper;

    public AttendanceSessionRepository(JsonFileHelper jsonHelper)
    {
        _jsonHelper = jsonHelper;
    }

    // Get all sessions from JSON
    public List<AttendanceSession> GetAll()
    {
        return _jsonHelper.DeserializeData<AttendanceSession>();
    }

    // Add new session
    public void Add(AttendanceSession session)
    {
        var sessions = GetAll();

        session.Id = sessions.Count == 0
            ? 1
            : sessions.Max(s => s.Id) + 1;

        sessions.Add(session);

        _jsonHelper.SerializeData(sessions);
    }

    // Check duplicate session
    public bool Exists(AttendanceSession session)
    {
        var sessions = GetAll();

        return sessions.Any(s =>
            s.BatchId == session.BatchId &&
            s.SessionDate.Date == session.SessionDate.Date &&
            s.StartTime == session.StartTime &&
            s.EndTime == session.EndTime);
    }
}