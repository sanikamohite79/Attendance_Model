namespace AttendanceAPI.DTOs;

public class AttendanceSessionResponseDto
{
    public int Id { get; set; }
    public int BatchId { get; set; }
    public int PolicyId { get; set; }
    public DateTime SessionDate { get; set; }
    public string SessionName { get; set; } = "";
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int GracePeriodMinutes { get; set; }
    public string Message { get; set; } = "";
}