using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Automation.Api.Models;

namespace School_Automation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly SchoolContext _context;

        public AttendanceController(SchoolContext context)
        {
            _context = context;
        }

        private int? GetReferenceId()
        {
            var refClaim = User.Claims.FirstOrDefault(c => c.Type == "ReferenceId");
            return refClaim != null && int.TryParse(refClaim.Value, out int refId) ? refId : null;
        }

        [HttpGet("student-attendance")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentAttendance()
        {
            var studentId = GetReferenceId();
            if (studentId == null) return Unauthorized("Student reference ID missing.");

            var currentYear = await _context.AcademicYearTables.FirstOrDefaultAsync(y => y.IsActive == true);
            var yearId = currentYear?.YearId ?? 0;

            var enrollment = await _context.EnrollmentTables
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.AcademicYearId == yearId);

            if (enrollment == null)
            {
                return Ok(new
                {
                    TotalPresent = 0,
                    TotalAbsent = 0,
                    TotalLeaves = 0,
                    OverallPercentage = 0,
                    Records = new List<object>()
                });
            }

            var attendanceRecords = await _context.AttendanceTables
                .Where(a => a.EnrollmentId == enrollment.EnrollmentId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            var totalPresent = attendanceRecords.Count(a => a.Status == "Present");
            var totalAbsent = attendanceRecords.Count(a => a.Status == "Absent");
            var totalLeaves = attendanceRecords.Count(a => a.Status == "Leave");
            var totalClasses = attendanceRecords.Count;
            
            int overallPercentage = totalClasses > 0 ? (int)Math.Round((double)totalPresent / totalClasses * 100) : 100;

            var formattedRecords = attendanceRecords.Select(a => new
            {
                Date = a.Date.ToString("yyyy-MM-dd"),
                Status = a.Status
            }).ToList();

            return Ok(new
            {
                TotalPresent = totalPresent,
                TotalAbsent = totalAbsent,
                TotalLeaves = totalLeaves,
                OverallPercentage = overallPercentage,
                Records = formattedRecords
            });
        }
    }
}
