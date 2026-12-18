using AttendanceAPI.DTOs;
using AttendanceAPI.Connectors;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDirectoryBrowser();

builder.Services.AddScoped<DatabaseConnector>();
builder.Services.AddScoped<JsonConnector>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/attendance-sessions",async ( CreateAttendanceSessionRequestDto request,DatabaseConnector database,JsonConnector json) =>
{
    // Validation
    if (request.BatchId <= 0)
        return Results.BadRequest("Invalid Batch ID.");

    if (request.PolicyId <= 0)
        return Results.BadRequest("Invalid Policy ID.");

    if (string.IsNullOrWhiteSpace(request.SessionName))
        return Results.BadRequest("Session name is required.");

    if (request.SessionDate == default ||
        request.StartTime == default ||
        request.EndTime == default)
        return Results.BadRequest("Date and time are required.");

    if (request.EndTime <= request.StartTime)
        return Results.BadRequest("Invalid session time.");

    if (request.GracePeriodMinutes < 0)
        return Results.BadRequest("Invalid grace period.");

    try
    {
        // Save in MySQL
        int id = await database.SaveAsync(request);

        // Create response
        var response = new AttendanceSessionResponseDto
        {
            Id = id,
            BatchId = request.BatchId,
            PolicyId = request.PolicyId,
            SessionDate = request.SessionDate,
            SessionName = request.SessionName,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            GracePeriodMinutes = request.GracePeriodMinutes,
            Message = "Attendance session created successfully."
        };

        // Save in JSON
        await json.SaveAsync(response);

        return Results.Ok(response);
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(ex.Message);
    }
});

app.Run();