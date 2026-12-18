using System.Text.Json;

namespace AttendanceAPI.Helpers;

public class JsonFileHelper
{
    private readonly string filePath = @"D:\TAP\Tfl_Attendance\Create_Session\Attendance_Sesstion\Data\attendance-sessions.json";

    public JsonFileHelper()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "[]");
        }
    }

    // Serialization: C# object to JSON
    public void SerializeData<T>(List<T> data)
    {
        string json = JsonSerializer.Serialize(
            data,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(filePath, json);
    }

    // Deserialization: JSON to C# object
    public List<T> DeserializeData<T>()
    {
        string json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<List<T>>(json)
               ?? new List<T>();
    }
}