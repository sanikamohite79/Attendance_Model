using System.Text.Json;
using AttendanceAPI.DTOs;

namespace AttendanceAPI.Connectors;

public class JsonConnector
{
    private readonly string _filePath;

    public JsonConnector(IWebHostEnvironment environment)
    {
        _filePath = @"D:\TAP\Tfl_Attendance\Create_Session\attendance_session\Data\attendance-sessions.json";
        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public async Task SaveAsync(AttendanceSessionResponseDto session)
    {
        string existingJson = await File.ReadAllTextAsync(_filePath);
        var sessions =JsonSerializer.Deserialize<List<AttendanceSessionResponseDto>>(existingJson) ?? new();
        sessions.Add(session);

        string json = JsonSerializer.Serialize(sessions, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(this._filePath, json);
    }
}