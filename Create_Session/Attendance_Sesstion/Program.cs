using AttendanceAPI.Helpers;
using AttendanceAPI.Repositories;
using AttendanceAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register JsonFileHelper
builder.Services.AddScoped<JsonFileHelper>();

// Register Repository
builder.Services.AddScoped<AttendanceSessionRepository>();

// Register Service
builder.Services.AddScoped<AttendanceSessionService>();

var app = builder.Build();

app.MapControllers();

app.Run();