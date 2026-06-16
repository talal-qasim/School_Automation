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

        public AttendanceController(SchoolContext context) => _context = context;

        private int? GetReferenceId()
        {
            var refClaim = User.Claims.FirstOrDefault(c => c.Type == "ReferenceId");
            return refClaim != null && int.TryParse(refClaim.Value, out int refId) ? refId : null;
        }

        private async Task<int?> GetInchargeSectionIdAsync(int teacherId)
        {
            return await _context.SectionTables
                .Where(s => s.InchargeTeacherId == teacherId && s.IsActive == true)
                .Select(s => (int?)s.SectionId)
                .FirstOrDefaultAsync();
        }

        [HttpGet("student-attendance")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentAttendance()
        {
            var studentId = GetReferenceId();
            if (studentId == null) return Unauthorized("Student reference ID missing.");

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var enrollment = await _context.EnrollmentTables
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.AcademicYearId == yearId && e.Status == "Active");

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
                Status = a.Status,
                LeaveType = a.LeaveType,
                LeaveReason = a.LeaveReason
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

        [HttpGet("section-roster")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetSectionRoster([FromQuery] string date)
        {
            var teacherId = GetReferenceId();
            if (teacherId == null) return Unauthorized();

            var sectionId = await GetInchargeSectionIdAsync(teacherId.Value);
            if (sectionId == null)
                return BadRequest(new { message = "You are not assigned as a section incharge." });

            if (!DateOnly.TryParse(date, out var attDate))
                return BadRequest(new { message = "Invalid date. Use yyyy-MM-dd." });

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var roster = await _context.EnrollmentTables
                .Include(e => e.Student)
                .Where(e => e.SectionId == sectionId && e.AcademicYearId == yearId && e.Status == "Active"
                    && e.Student.Status == "FinalApproved")
                .OrderBy(e => e.RollNumber).ThenBy(e => e.Student.FullName)
                .Select(e => new
                {
                    e.EnrollmentId,
                    e.Student.FullName,
                    e.RollNumber,
                    Attendance = _context.AttendanceTables
                        .Where(a => a.EnrollmentId == e.EnrollmentId && a.Date == attDate)
                        .Select(a => new { a.AttendanceId, a.Status, a.LeaveType, a.LeaveReason })
                        .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(new { SectionId = sectionId, Date = attDate.ToString("yyyy-MM-dd"), Students = roster });
        }

        public class AttendanceMarkDto
        {
            public int EnrollmentId { get; set; }
            public string Status { get; set; } = "Present";
            public string? LeaveType { get; set; }
            public string? LeaveReason { get; set; }
        }

        public class AttendanceSaveRequest
        {
            public string Date { get; set; } = "";
            /// <summary>Required when editing attendance for a past date with status changes.</summary>
            public string? EditReason { get; set; }
            public List<AttendanceMarkDto> Records { get; set; } = new();
        }

        [HttpPost("mark")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> MarkAttendance([FromBody] AttendanceSaveRequest request)
        {
            var teacherId = GetReferenceId();
            if (teacherId == null) return Unauthorized();

            var sectionId = await GetInchargeSectionIdAsync(teacherId.Value);
            if (sectionId == null)
                return BadRequest(new { message = "You are not assigned as a section incharge." });

            if (!DateOnly.TryParse(request.Date, out var attDate))
                return BadRequest(new { message = "Invalid date." });

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var validEnrollmentIds = await _context.EnrollmentTables
                .Where(e => e.SectionId == sectionId && e.AcademicYearId == yearId && e.Status == "Active")
                .Select(e => e.EnrollmentId)
                .ToListAsync();

            bool isPastDate = attDate < DateOnly.FromDateTime(DateTime.Today);

            foreach (var rec in request.Records)
            {
                if (!validEnrollmentIds.Contains(rec.EnrollmentId))
                    return BadRequest(new { message = $"Enrollment {rec.EnrollmentId} is not in your section." });

                var existing = await _context.AttendanceTables
                    .FirstOrDefaultAsync(a => a.EnrollmentId == rec.EnrollmentId && a.Date == attDate);

                if (existing != null)
                {
                    bool statusChanged = existing.Status != rec.Status;
                    if (isPastDate && statusChanged && string.IsNullOrWhiteSpace(request.EditReason))
                    {
                        return BadRequest(new { message = "EditReason is required when changing past attendance." });
                    }

                    if (statusChanged)
                    {
                        _context.AttendanceEditLogs.Add(new AttendanceEditLog
                        {
                            AttendanceId = existing.AttendanceId,
                            EditedByTeacherId = teacherId.Value,
                            EditedOn = DateTime.Now,
                            OldStatus = existing.Status,
                            NewStatus = rec.Status,
                            Reason = request.EditReason?.Trim()
                        });
                    }

                    existing.Status = rec.Status;
                    existing.LeaveType = rec.Status == "Leave" ? rec.LeaveType : null;
                    existing.LeaveReason = rec.Status == "Leave" ? rec.LeaveReason : null;
                    existing.MarkedByTeacherId = teacherId.Value;
                    existing.MarkedOn = DateTime.Now;
                }
                else
                {
                    _context.AttendanceTables.Add(new AttendanceTable
                    {
                        EnrollmentId = rec.EnrollmentId,
                        Date = attDate,
                        Status = rec.Status,
                        LeaveType = rec.Status == "Leave" ? rec.LeaveType : null,
                        LeaveReason = rec.Status == "Leave" ? rec.LeaveReason : null,
                        MarkedByTeacherId = teacherId.Value,
                        MarkedOn = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Attendance saved.", count = request.Records.Count });
        }
    }
}
