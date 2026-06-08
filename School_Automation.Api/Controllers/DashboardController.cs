using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Automation.Api.Models;
using System.Security.Claims;

namespace School_Automation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly SchoolContext _context;

        public DashboardController(SchoolContext context)
        {
            _context = context;
        }

        private int? GetReferenceId()
        {
            var refClaim = User.Claims.FirstOrDefault(c => c.Type == "ReferenceId");
            return refClaim != null && int.TryParse(refClaim.Value, out int refId) ? refId : null;
        }

        [HttpGet("student-stats")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentStats()
        {
            var studentId = GetReferenceId();
            if (studentId == null) return Unauthorized("Student reference ID missing.");

            // Find current academic year (assuming the latest one or active one)
            var currentYear = await _context.AcademicYearTables.FirstOrDefaultAsync(y => y.IsActive == true);
            var yearId = currentYear?.YearId ?? 0;

            var enrollment = await _context.EnrollmentTables
                .Include(e => e.Class)
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.AcademicYearId == yearId);

            if (enrollment == null)
            {
                return Ok(new { Attendance = 0, UpcomingExams = 0, UnreadNotices = 0, ClassName = "Not Enrolled" });
            }

            var totalClasses = await _context.AttendanceTables.CountAsync(a => a.EnrollmentId == enrollment.EnrollmentId);
            var presentClasses = await _context.AttendanceTables.CountAsync(a => a.EnrollmentId == enrollment.EnrollmentId && a.Status == "Present");
            var attendancePercentage = totalClasses > 0 ? (int)Math.Round((double)presentClasses / totalClasses * 100) : 100;

            var upcomingExams = await _context.ExamScheduleTables
                .CountAsync(e => e.ClassId == enrollment.ClassId && e.AcademicYearId == yearId);

            var unreadNotices = await _context.NoticeBoardTables.CountAsync(n => n.IsActive == true);

            return Ok(new
            {
                Attendance = attendancePercentage,
                UpcomingExams = upcomingExams,
                UnreadNotices = unreadNotices,
                ClassName = enrollment.Class.ClassName
            });
        }

        [HttpGet("teacher-stats")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetTeacherStats()
        {
            var teacherId = GetReferenceId();
            if (teacherId == null) return Unauthorized("Teacher reference ID missing.");

            var currentYear = await _context.AcademicYearTables.FirstOrDefaultAsync(y => y.IsActive == true);
            var yearId = currentYear?.YearId ?? 0;

            var assignments = await _context.TeacherAssignmentTables
                .Where(t => t.TeacherId == teacherId && t.YearId == yearId)
                .Select(t => t.ClassId)
                .Distinct()
                .ToListAsync();

            int totalStudents = 0;
            if (assignments.Any())
            {
                totalStudents = await _context.EnrollmentTables
                    .CountAsync(e => assignments.Contains(e.ClassId) && e.AcademicYearId == yearId);
            }

            var activeLessonPlans = await _context.LessonPlanTables
                .CountAsync(l => l.TeacherId == teacherId && l.Status == "Pending");

            // Mock exams to grade logic for now (could count Pending Results)
            var examsToGrade = await _context.ResultTables
                .CountAsync(r => r.EnteredByTeacherId == teacherId && r.Status == "Pending");

            return Ok(new
            {
                TotalStudents = totalStudents,
                ActiveLessonPlans = activeLessonPlans,
                ExamsToGrade = examsToGrade
            });
        }
    }
}
