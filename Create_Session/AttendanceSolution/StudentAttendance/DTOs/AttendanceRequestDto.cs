namespace StudentAttendance.DTOs;

public class AttendanceRequestDto
{
    public int StudentId { get; set; }
    public DateTime AttendanceDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
