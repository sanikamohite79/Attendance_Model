using attendance_session.Models;
using attendance_session.DTOs;
using attendance_session.Connectors;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>{options.AddPolicy("ReactPolicy", policy => {policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod(); });});

var app = builder.Build();

app.UseCors("ReactPolicy");

string filePath = @"D:\TAP\Tfl_Attendance\Create_Session\Attendance_frontend\Data\Attendance.json";

Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

var jsonConnector = new JsonSerialization();

// GET: Check API
// GET: Check API
app.MapGet("/", () =>
{
    return Results.Ok("Attendance Session API is running");
});

// GET: Display all attendance sessions
app.MapGet("/api/attendance-sessions", async () =>
{
    var sessions = await jsonConnector.ReadData(filePath);
    return Results.Ok(sessions);
});

// POST: Create Attendance Session
app.MapPost("/api/attendance-sessions", async (CreateAttendanceSessionRequestDto request) =>
{
    try
    {
        // 1. Read existing JSON data
        var sessions = await jsonConnector.ReadData(filePath);

        // 2. Create new session
        var session = new AttendanceSession
        {
            Id = sessions.Count == 0 ? 1 : sessions.Max(x => x.Id) + 1,
            BatchId = request.BatchId,
            SessionName = request.SessionName,
            SessionDate = request.SessionDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Status = request.Status
        };

        // 3. Add session to list
        sessions.Add(session);

        // 4. Save data into JSON file
        await jsonConnector.SaveData(filePath, sessions);

        // 5. Display saved file location
        Console.WriteLine("Data saved successfully!");
        Console.WriteLine("File Path: " + filePath);

        // 6. Convert Model to Response DTO
        var response = new AttendanceSessionResponseDto
        {
            Id = session.Id,
            BatchId = session.BatchId,
            SessionName = session.SessionName,
            SessionDate = session.SessionDate,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            Status = session.Status
        };

        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.Run();