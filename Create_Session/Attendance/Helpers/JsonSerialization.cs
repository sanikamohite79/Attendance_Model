using System.Text.Json;
using attendance_session.Models;

namespace attendance_session.Connectors
{
    public class JsonSerialization
    {
        // Deserialization: JSON to C# Object
        public async Task<List<AttendanceSession>> ReadData(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new List<AttendanceSession>();
            }
            string json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<List<AttendanceSession>>(json)
            ?? new List<AttendanceSession>();
        }

        // Serialization: C# Object to JSON
        public async Task SaveData(string filePath, List<AttendanceSession> sessions)
        {
            string json = JsonSerializer.Serialize(sessions,new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(filePath, json);
        }
    }
}