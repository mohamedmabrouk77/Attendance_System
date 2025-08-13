namespace Attendance_System.Dtos
{
    public class AttendanceSummaryDto
    {
        public List<AttendanceRecordDto> AttendanceList { get; set; }
        public List<AbsentRecordDto> AbsentEmployees { get; set; } 
    }
}
