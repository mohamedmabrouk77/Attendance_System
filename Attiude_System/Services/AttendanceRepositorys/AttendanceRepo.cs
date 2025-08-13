using Attendance_System.AppDbContext;
using Attendance_System.Dtos;
using Attendance_System.Models;
using Hangfire.Console;
using Hangfire.Server;
using Microsoft.EntityFrameworkCore;

namespace Attendance_System.Services.AttendanceRepositorys
{
    public class AttendanceRepo : IAttendanceRepo
    {
        private readonly dbcontext _context;

        public AttendanceRepo(dbcontext context)
        {
            _context = context;
        }

        public string RegisterEmployee(RegisterDto registerDto)
        {
            var existingEmployee = _context.Employees.FirstOrDefault(e => e.Fingerprint == registerDto.Fingerprint);
            if (existingEmployee != null)
                return "Fingerprint already registered.";

            var employee = new Employee
            {
                Name = registerDto.Name,
                Fingerprint = registerDto.Fingerprint
            };

            _context.Employees.Add(employee);
            _context.SaveChanges();

            return "Employee registered successfully.";
        }

        public string RecordAttendance(FingerDto fingerprintDto)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.Fingerprint == fingerprintDto.Fingerprint);
            if (employee == null)
                return "Employee not found.";

            var now = DateTime.UtcNow;
            var officialStartTime = now.Date.AddHours(8);
            var allowedEndTime = now.Date.AddHours(8).AddMinutes(5);

            if (now > allowedEndTime.AddMinutes(1))
                return "Attendance window closed. You are considered absent.";

            bool isLate = now > officialStartTime;
            TimeSpan? lateBy = isLate ? now - officialStartTime : null;

            var attendance = new Attendance
            {
                EmployeeId = employee.Id,
                CheckInTime = now,
                IsLate = isLate,
                LateBy = lateBy
            };

            _context.Attendances.Add(attendance);
            _context.SaveChanges();

            return isLate ? $"Attendance recorded. Late by {lateBy?.Minutes} minutes." : "Attendance recorded on time.";
        }

        public AttendanceSummaryDto GetAttendanceSummary()
        {
            var today = DateTime.UtcNow.Date;
            var allEmployees = _context.Employees.ToList();
            var attendances = _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.CheckInTime.Date == today)
                .ToList();

            var officialStartTime = today.AddHours(17).AddMinutes(10);

            var allAttendances = attendances
                .Select(a => new AttendanceRecordDto
                {
                    EmployeeName = a.Employee.Name,
                    CheckInTime = a.CheckInTime,
                    LateByMinutes = a.CheckInTime <= officialStartTime ? 0 : Math.Round((a.CheckInTime - officialStartTime).TotalMinutes, 2)
                })
                .ToList();

            var presentEmployeeIds = attendances.Select(a => a.EmployeeId).Distinct().ToList();

            var absentEmployees = allEmployees
                .Where(e => !presentEmployeeIds.Contains(e.Id))
                .Select(e => new AbsentRecordDto
                {
                    EmployeeName = e.Name,
                    Status = "Absent"
                })
                .ToList();

            return new AttendanceSummaryDto
            {
                AttendanceList = allAttendances,
                AbsentEmployees = absentEmployees
            };
        }

        public void MarkLateEmployees(PerformContext context)
        {
            var today = DateTime.UtcNow.Date;
            var officialStartTime = today.AddHours(17).AddMinutes(10);

            var lateAttendances = _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.CheckInTime.Date == today && a.CheckInTime > officialStartTime)
                .ToList();

            if (lateAttendances.Any())
            {
                context.WriteLine("Late Employees:");
                foreach (var employee in lateAttendances)
                {
                    var lateByMinutes = Math.Round((employee.CheckInTime - officialStartTime).TotalMinutes, 2);
                    context.WriteLine($"- {employee.Employee.Name} | Late by: {lateByMinutes} minutes");
                }
            }
            else
            {
                context.WriteLine("No late employees today.");
            }

            context.WriteLine("Late employees check completed.");
        }

        public void MarkAbsentees(PerformContext context)
        {
            var now = DateTime.UtcNow;
            var today = now.Date;
            var cutoffTime = today.AddHours(17).AddMinutes(15);

            if (now < cutoffTime)
            {
                context.WriteLine($"It's not time yet. Current time: {now}, cutoff time: {cutoffTime}");
                return;
            }

            var allEmployees = _context.Employees.ToList();
            var presentEmployeeIds = _context.Attendances
                .Where(a => a.CheckInTime.Date == today)
                .Select(a => a.EmployeeId)
                .Distinct()
                .ToList();

            var absentEmployees = allEmployees.Where(e => !presentEmployeeIds.Contains(e.Id)).ToList();

            if (absentEmployees.Any())
            {
                foreach (var employee in absentEmployees)
                {
                    var attendance = new Attendance
                    {
                        EmployeeId = employee.Id,
                        CheckInTime = now,
                        IsLate = false,
                        LateBy = TimeSpan.Zero
                    };

                    _context.Attendances.Add(attendance);
                    context.WriteLine($"{employee.Name} is absent.");
                }

                _context.SaveChanges();
            }
            else
            {
                context.WriteLine("No absent employees today.");
            }

            context.WriteLine("Absence marking job completed.");
        }

        public string CheckOutAttendance(FingerDto fingerprintDto)
        {
            if (fingerprintDto == null || string.IsNullOrEmpty(fingerprintDto.Fingerprint))
                return "Invalid fingerprint data.";

            try
            {
                var employee = _context.Employees.FirstOrDefault(e => e.Fingerprint == fingerprintDto.Fingerprint);
                if (employee == null)
                    return "Employee not found.";

                var today = DateTime.UtcNow.Date;

                var attendance = _context.Attendances
                    .FirstOrDefault(a => a.EmployeeId == employee.Id && a.CheckInTime.Date == today);

                if (attendance == null)
                    return "No check-in record found for today.";

                if (attendance.CheckOutTime != null)
                {
                    var checkOut = attendance.CheckOutTime?.ToLocalTime().ToString("hh:mm tt") ?? "N/A";
                    return $"Already checked out at {checkOut}";
                }

                attendance.CheckOutTime = DateTime.UtcNow;
                _context.SaveChanges();

                var newCheckOutFormatted = attendance.CheckOutTime?.ToLocalTime().ToString("hh:mm tt") ?? "N/A";
                return $"Check-out recorded at {newCheckOutFormatted}";
            }
            catch (Exception ex)
            {
                return $"An error occurred: {ex.Message}";
            }
        }

    }
}
