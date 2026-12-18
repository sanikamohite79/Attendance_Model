namespace attendance_session.DTOs
{
    public class CreateAttendanceSessionRequestDto
    {
        public int BatchId { get; set; }
        public string SessionName { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Status { get; set; }
    }
}