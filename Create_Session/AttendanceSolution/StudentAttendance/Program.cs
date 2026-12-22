using StudentAttendance.Connectors;
using StudentAttendance.DTOs;
using StudentAttendance.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174",
                "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors("ReactClient");

var filePath = Path.Combine(
    app.Environment.ContentRootPath,
    "Data",
    "attendance.json");

Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

var storage = new JsonAttendanceStorage(filePath);

// Mark attendance for one student on one date.
app.MapPost("/api/attendance/mark", async (AttendanceRequestDto request) =>
{
    if (request.StudentId <= 0)
        return Results.BadRequest("Student ID must be greater than zero.");

    if (request.AttendanceDate == default)
        return Results.BadRequest("A valid attendance date is required.");

    string[] allowedStatuses = ["Present", "Absent", "Late", "Excused"];

    if (string.IsNullOrWhiteSpace(request.Status) ||
        !allowedStatuses.Contains(request.Status, StringComparer.OrdinalIgnoreCase))
    {
        return Results.BadRequest("Status must be Present, Absent, Late, or Excused.");
    }

    var records = await storage.ReadData();

    bool alreadyMarked = records.Any(record =>
        record.StudentId == request.StudentId &&
        record.AttendanceDate.Date == request.AttendanceDate.Date);

    if (alreadyMarked)
        return Results.Conflict("Attendance is already marked for this student on this date.");

    int newId = records.Count == 0 ? 1 : records.Max(record => record.Id) + 1;

    var attendance = new Attendance
    {
        Id = newId,
        StudentId = request.StudentId,
        AttendanceDate = request.AttendanceDate.Date,
        Status = allowedStatuses.First(status =>
            status.Equals(request.Status, StringComparison.OrdinalIgnoreCase)),
        MarkedAt = DateTime.Now
    };

    records.Add(attendance);
    await storage.WriteData(records);

    return Results.Created($"/api/attendance/{attendance.Id}", attendance);
});

// Get all attendance records, or filter by date:
// GET /api/attendance
// GET /api/attendance?date=2026-12-18
app.MapGet("/api/attendance", async (DateTime? date) =>
{
    var records = await storage.ReadData();

    if (date.HasValue)
    {
        records = records
            .Where(record => record.AttendanceDate.Date == date.Value.Date)
            .ToList();
    }

    return Results.Ok(records);
});

// Get attendance history for one student.
app.MapGet("/api/attendance/student/{studentId:int}", async (int studentId) =>
{
    if (studentId <= 0)
        return Results.BadRequest("Student ID must be greater than zero.");

    var records = await storage.ReadData();

    var studentRecords = records
        .Where(record => record.StudentId == studentId)
        .OrderByDescending(record => record.AttendanceDate)
        .ToList();

    return Results.Ok(studentRecords);
});

app.Run();
