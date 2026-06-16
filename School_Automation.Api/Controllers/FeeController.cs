using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Automation.Api.Models;

namespace School_Automation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FeeController : ControllerBase
    {
        private readonly SchoolContext _context;

        public FeeController(SchoolContext context) => _context = context;

        private int? GetReferenceId()
        {
            var refClaim = User.Claims.FirstOrDefault(c => c.Type == "ReferenceId");
            return refClaim != null && int.TryParse(refClaim.Value, out int refId) ? refId : null;
        }

        [HttpGet("student-fee")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentFeeStatus()
        {
            var studentId = GetReferenceId();
            if (studentId == null) return Unauthorized();

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var enrollment = await _context.EnrollmentTables
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.AcademicYearId == yearId && e.Status == "Active");

            if (enrollment == null)
                return Ok(new { CurrentBalance = 0m, Records = Array.Empty<object>() });

            var ledgers = await _context.FeeLedgerTables
                .Where(l => l.EnrollmentId == enrollment.EnrollmentId)
                .OrderByDescending(l => l.LedgerId)
                .ToListAsync();

            decimal balance = ledgers.Sum(l => (l.NetPayable ?? 0) - l.AmountPaid);

            var records = ledgers.Select(l => new
            {
                Month = l.MonthName,
                FeeType = l.FeeType,
                AmountDue = (l.NetPayable ?? 0) - l.AmountPaid,
                AmountPaid = l.AmountPaid,
                Status = l.Status
            });

            return Ok(new { CurrentBalance = balance, Records = records });
        }
    }
}
