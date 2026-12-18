using Microsoft.AspNetCore.Mvc;
using AttendanceAPI.DTOs;
using AttendanceAPI.Services;

namespace AttendanceAPI.Controllers;

[ApiController]
[Route("api/attendance-sessions")]
public class AttendanceSessionsController : ControllerBase
{
    private readonly AttendanceSessionService _service;

    public AttendanceSessionsController(
        AttendanceSessionService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult CreateSession(CreateAttendanceSessionDto dto)
    {
        try
        {
            var result = _service.CreateSession(dto);

            return Ok(new
            {
                message = "Session created successfully.",
                data = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet]
    public IActionResult GetAllSessions()
    {
        var result = _service.GetAllSessions();

        return Ok(result);
    }
}