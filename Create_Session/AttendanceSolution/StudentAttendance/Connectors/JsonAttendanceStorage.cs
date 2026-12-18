using System.Text.Json;
using StudentAttendance.Models;

namespace StudentAttendance.Connectors;

public class JsonAttendanceStorage
{
    private readonly string _filePath;

    public JsonAttendanceStorage(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<List<Attendance>> ReadData()
    {
        if (!File.Exists(_filePath))
            return new List<Attendance>();

        string json = await File.ReadAllTextAsync(_filePath);

        if (string.IsNullOrWhiteSpace(json))
            return new List<Attendance>();

        return JsonSerializer.Deserialize<List<Attendance>>(json)
               ?? new List<Attendance>();
    }

    public async Task WriteData(List<Attendance> records)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(records, options);
        await File.WriteAllTextAsync(_filePath, json);
    }
}
