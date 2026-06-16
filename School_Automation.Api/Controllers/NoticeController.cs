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
    public class NoticeController : ControllerBase
    {
        private readonly SchoolContext _context;

        public NoticeController(SchoolContext context) => _context = context;

        private int? GetReferenceId()
        {
            var c = User.Claims.FirstOrDefault(x => x.Type == "ReferenceId");
            return c != null && int.TryParse(c.Value, out int id) ? id : null;
        }

        [HttpGet("active-notices")]
        public async Task<IActionResult> GetActiveNotices()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            var refId = GetReferenceId();
            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            IQueryable<NoticeBoardTable> q = _context.NoticeBoardTables.Where(n => n.IsActive == true);

            if (role == "Student" && refId.HasValue)
            {
                var enr = await _context.EnrollmentTables
                    .FirstOrDefaultAsync(e => e.StudentId == refId && e.AcademicYearId == yearId);
                if (enr != null)
                {
                    q = q.Where(n => n.NoticeType == "All"
                        || (n.NoticeType == "Class" && n.ClassId == enr.ClassId)
                        || (n.NoticeType == "Section" && n.SectionId == enr.SectionId));
                }
            }
            else if (role == "Teacher" && refId.HasValue)
            {
                var classIds = await _context.TeacherAssignmentTables
                    .Where(t => t.TeacherId == refId && t.YearId == yearId)
                    .Select(t => t.ClassId).Distinct().ToListAsync();
                var sectionId = await _context.SectionTables
                    .Where(s => s.InchargeTeacherId == refId).Select(s => s.SectionId).FirstOrDefaultAsync();

                q = q.Where(n => n.NoticeType == "All"
                    || (n.NoticeType == "Class" && n.ClassId != null && classIds.Contains(n.ClassId.Value))
                    || (n.NoticeType == "Section" && n.SectionId == sectionId));
            }

            var notices = await q.OrderByDescending(n => n.PostedOn).ToListAsync();
            return Ok(notices.Select(n => new
            {
                Id = n.NoticeId,
                Title = n.Title,
                Content = n.Content,
                Type = n.NoticeType ?? "All",
                Date = n.PostedOn?.ToString("yyyy-MM-dd") ?? ""
            }));
        }
    }
}
