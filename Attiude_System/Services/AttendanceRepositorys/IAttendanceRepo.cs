using Attendance_System.Dtos;
using Hangfire.Server;

namespace Attendance_System.Services.AttendanceRepositorys
{
    public interface IAttendanceRepo
    {
        string RecordAttendance(FingerDto fingerprintDto);
        void MarkAbsentees(PerformContext context);
        void MarkLateEmployees(PerformContext context);
        string RegisterEmployee(RegisterDto registerDto);
        AttendanceSummaryDto GetAttendanceSummary();
        public string CheckOutAttendance(FingerDto fingerprintDto);

    }
}
