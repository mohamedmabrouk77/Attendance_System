using Attendance_System.Dtos;
using Attendance_System.Services.AttendanceRepositorys;
using Microsoft.AspNetCore.Mvc;

namespace Attendance_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceRepo _attendanceRepo;

        public AttendanceController(IAttendanceRepo attendanceRepo)
        {
            _attendanceRepo = attendanceRepo;
        }

        [HttpPost("register")]
        public ActionResult<string> RegisterEmployee(RegisterDto registerDto)
        {
            var result = _attendanceRepo.RegisterEmployee(registerDto);
            return Ok(result);
        }

        [HttpPost("record-attendance")]
        public ActionResult<string> RecordAttendance(FingerDto fingerprintDto)
        {
            var result = _attendanceRepo.RecordAttendance(fingerprintDto);
            return Ok(result);
        }

        [HttpGet("summary")]
        public ActionResult<AttendanceSummaryDto> GetSummary()
        {
            var summary = _attendanceRepo.GetAttendanceSummary();
            return Ok(summary);
        }

        [HttpPost("checkout")]
        public IActionResult Checkout([FromBody] FingerDto dto)
        {
            var result = _attendanceRepo.CheckOutAttendance(dto);
            return Ok(result);
        }


    }
}
