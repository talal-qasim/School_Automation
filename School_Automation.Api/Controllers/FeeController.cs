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

        public FeeController(SchoolContext context)
        {
            _context = context;
        }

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
            if (studentId == null) return Unauthorized("Student reference ID missing.");

            var currentYear = await _context.AcademicYearTables.FirstOrDefaultAsync(y => y.IsActive == true);
            var yearId = currentYear?.YearId ?? 0;

            var enrollment = await _context.EnrollmentTables
                .Include(e => e.Class)
                .ThenInclude(c => c.FeeStructureTables)
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.AcademicYearId == yearId);

            if (enrollment == null)
            {
                return Ok(new { CurrentBalance = 0, Records = new List<object>() });
            }

            var feePayments = await _context.FeePaymentTables
                .Where(f => f.EnrollmentId == enrollment.EnrollmentId)
                .OrderByDescending(f => f.Year).ThenByDescending(f => f.Month)
                .ToListAsync();

            var records = feePayments.Select(f => new
            {
                Month = f.Month,
                Year = f.Year,
                AmountPaid = $"Rs. {f.AmountPaid}",
                PaymentDate = "N/A", // Not stored in schema exactly, or could be CreatedOn if existed
                ReceiptNo = f.ReceiptNumber,
                Status = "Paid"
            }).ToList();

            // Calculate current balance based on fee structure
            var feeStructure = enrollment.Class?.FeeStructureTables?.FirstOrDefault(f => f.YearId == yearId);
            decimal currentBalance = feeStructure != null ? feeStructure.MonthlyFee : 0m;
            // Simplified logic: Assume current month is pending if not in records
            
            return Ok(new
            {
                CurrentBalance = currentBalance,
                Records = records
            });
        }

    }
}
