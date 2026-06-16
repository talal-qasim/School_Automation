using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Automation.Api.Models;

namespace School_Automation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly SchoolContext _context;

        public DashboardController(SchoolContext context) => _context = context;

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
            if (studentId == null) return Unauthorized();

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var enrollment = await _context.EnrollmentTables
                .Include(e => e.Class)
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.AcademicYearId == yearId && e.Status == "Active");

            if (enrollment == null)
                return Ok(new { Attendance = 0, UpcomingExams = 0, UnreadNotices = 0, ClassName = "Not Enrolled" });

            var total = await _context.AttendanceTables.CountAsync(a => a.EnrollmentId == enrollment.EnrollmentId);
            var present = await _context.AttendanceTables.CountAsync(a => a.EnrollmentId == enrollment.EnrollmentId && a.Status == "Present");
            int attPct = total > 0 ? (int)Math.Round(present * 100.0 / total) : 100;

            var exams = await _context.ExamScheduleTables
                .CountAsync(e => e.ClassId == enrollment.ClassId && e.AcademicYearId == yearId);

            var notices = await _context.NoticeBoardTables.CountAsync(n =>
                n.IsActive == true && (
                    n.NoticeType == "All"
                    || (n.NoticeType == "Class" && n.ClassId == enrollment.ClassId)
                    || (n.NoticeType == "Section" && n.SectionId == enrollment.SectionId)));

            decimal feeDue = await _context.FeeLedgerTables
                .Where(l => l.EnrollmentId == enrollment.EnrollmentId && l.Status != "Paid")
                .Select(l => (l.NetPayable ?? 0) - l.AmountPaid)
                .DefaultIfEmpty(0m)
                .SumAsync();

            return Ok(new
            {
                Attendance = attPct,
                UpcomingExams = exams,
                UnreadNotices = notices,
                ClassName = enrollment.Class.ClassName,
                FeeDue = feeDue
            });
        }

        [HttpGet("teacher-stats")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetTeacherStats()
        {
            var teacherId = GetReferenceId();
            if (teacherId == null) return Unauthorized();

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var sectionId = await _context.SectionTables
                .Where(s => s.InchargeTeacherId == teacherId && s.IsActive == true)
                .Select(s => s.SectionId).FirstOrDefaultAsync();

            int totalStudents = 0;
            if (sectionId > 0)
            {
                totalStudents = await _context.EnrollmentTables.CountAsync(e =>
                    e.SectionId == sectionId && e.AcademicYearId == yearId && e.Status == "Active");
            }

            var pendingLP = await _context.LessonPlanTables
                .CountAsync(l => l.TeacherId == teacherId && l.Status == "Pending");

            var draftResults = await _context.ResultTables
                .CountAsync(r => r.EnteredByTeacherId == teacherId && r.Status == "Draft");

            return Ok(new
            {
                TotalStudents = totalStudents,
                IsSectionIncharge = sectionId > 0,
                ActiveLessonPlans = pendingLP,
                ExamsToGrade = draftResults
            });
        }
    }
}
