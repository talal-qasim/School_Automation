using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Automation.Api.Models;

namespace School_Automation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LessonPlanController : ControllerBase
    {
        private readonly SchoolContext _context;

        public LessonPlanController(SchoolContext context) => _context = context;

        private int? GetReferenceId()
        {
            var refClaim = User.Claims.FirstOrDefault(c => c.Type == "ReferenceId");
            return refClaim != null && int.TryParse(refClaim.Value, out int refId) ? refId : null;
        }

        [HttpGet("student-lessons")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentLessonPlans()
        {
            var studentId = GetReferenceId();
            if (studentId == null) return Unauthorized("Student reference ID missing.");

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var enrollment = await _context.EnrollmentTables
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.AcademicYearId == yearId && e.Status == "Active");

            if (enrollment == null)
                return Ok(new List<object>());

            var lessonPlans = await _context.LessonPlanTables
                .Include(lp => lp.Subject)
                .Include(lp => lp.LessonPlanDetailTables)
                .Where(lp => lp.ClassId == enrollment.ClassId
                    && (lp.SectionId == null || lp.SectionId == enrollment.SectionId))
                .OrderByDescending(lp => lp.CreatedOn)
                .ToListAsync();

            var records = new List<object>();
            foreach (var lp in lessonPlans)
            {
                foreach (var detail in lp.LessonPlanDetailTables)
                {
                    records.Add(new
                    {
                        Date = lp.CreatedOn?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd"),
                        Subject = lp.Subject?.SubjectName ?? "Unknown Subject",
                        Topic = detail.Topic,
                        Desc = detail.Description,
                        SectionId = lp.SectionId
                    });
                }
            }

            return Ok(records);
        }

        [HttpGet("teacher-lessons")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetTeacherLessonPlans()
        {
            var teacherId = GetReferenceId();
            if (teacherId == null) return Unauthorized();

            var plans = await _context.LessonPlanTables
                .Include(lp => lp.Subject)
                .Include(lp => lp.Class)
                .Include(lp => lp.Section)
                .Include(lp => lp.LessonPlanDetailTables)
                .Where(lp => lp.TeacherId == teacherId)
                .OrderByDescending(lp => lp.CreatedOn)
                .ToListAsync();

            var records = plans.Select(lp => new
            {
                lp.LessonPlanId,
                ClassName = lp.Class?.ClassName,
                SectionName = lp.Section?.SectionName,
                Subject = lp.Subject?.SubjectName,
                lp.Status,
                lp.CreatedOn,
                Details = lp.LessonPlanDetailTables.Select(d => new { d.Topic, d.Description })
            });

            return Ok(records);
        }
    }
}
