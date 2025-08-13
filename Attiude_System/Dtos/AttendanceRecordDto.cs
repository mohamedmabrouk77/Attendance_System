namespace Attendance_System.Dtos
{
    public class AttendanceRecordDto
    {
        public string EmployeeName { get; set; }
        public DateTime CheckInTime { get; set; }
        public double? LateByMinutes { get; set; } 
    }
}
