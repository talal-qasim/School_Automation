using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Automation.Api.Models;

namespace School_Automation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ResultsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public ResultsController(SchoolContext context) => _context = context;

        private int? GetReferenceId()
        {
            var refClaim = User.Claims.FirstOrDefault(c => c.Type == "ReferenceId");
            return refClaim != null && int.TryParse(refClaim.Value, out int refId) ? refId : null;
        }

        private static string CalculateGrade(int obtained, int total)
        {
            if (total <= 0) return "F";
            double pct = obtained * 100.0 / total;
            if (pct >= 90) return "A+";
            if (pct >= 80) return "A";
            if (pct >= 70) return "B";
            if (pct >= 60) return "C";
            if (pct >= 50) return "D";
            return "F";
        }

        private async Task<(bool Ok, int? SectionId, string? Error)> ResolveTeacherAssignmentAsync(
            int teacherId, int classId, int subjectId, int yearId, int? sectionId)
        {
            var assignments = await _context.TeacherAssignmentTables
                .Where(ta => ta.TeacherId == teacherId
                    && ta.ClassId == classId
                    && ta.SubjectId == subjectId
                    && ta.YearId == yearId)
                .ToListAsync();

            if (assignments.Count == 0)
                return (false, null, "You are not assigned to teach this class and subject.");

            if (sectionId.HasValue)
            {
                if (!assignments.Any(a => a.SectionId == sectionId))
                    return (false, null, "You are not assigned to this section.");
                return (true, sectionId, null);
            }

            var withSection = assignments.Where(a => a.SectionId != null).Select(a => a.SectionId).Distinct().ToList();
            if (withSection.Count == 1)
                return (true, withSection[0], null);
            if (withSection.Count > 1)
                return (false, null, "sectionId is required — you teach this subject in multiple sections.");

            return (true, null, null);
        }

        [HttpGet("student-results")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentResults([FromQuery] string spell = "First Spell", [FromQuery] string? assessmentType = null)
        {
            var studentId = GetReferenceId();
            if (studentId == null) return Unauthorized();

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var enrollment = await _context.EnrollmentTables
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.AcademicYearId == yearId);

            if (enrollment == null) return Ok(new { Records = Array.Empty<object>() });

            string assess = assessmentType ?? spell;
            var query = _context.ResultTables
                .Include(r => r.Subject)
                .Where(r => r.EnrollmentId == enrollment.EnrollmentId && r.Status == "FinalApproved");

            if (assess == "Monthly Test")
                query = query.Where(r => r.AssessmentType == "Monthly Test" && r.MonthName == spell);
            else
                query = query.Where(r => r.AssessmentType == assess && r.SpellName == spell);

            var results = await query.OrderBy(r => r.Subject.SubjectName).ToListAsync();

            var records = results.Select(r => new
            {
                Id = r.ResultId,
                Subject = r.Subject.SubjectName,
                Marks = r.MarksObtained,
                Total = r.TotalMarks,
                Grade = r.Grade,
                AssessmentType = r.AssessmentType,
                MonthName = r.MonthName,
                Status = r.Status,
                Date = r.CreatedOn.ToString("yyyy-MM-dd")
            });

            int sumObtained = results.Sum(r => r.MarksObtained);
            int sumTotal = results.Sum(r => r.TotalMarks);
            double pct = sumTotal > 0 ? sumObtained * 100.0 / sumTotal : 0;

            return Ok(new
            {
                Percentage = Math.Round(pct, 1),
                TotalSubjects = results.Count,
                Records = records
            });
        }

        /// <summary>Load roster for teacher results entry (mirrors WPF TeacherDashboard).</summary>
        [HttpGet("teacher-roster")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetTeacherRoster(
            [FromQuery] int classId,
            [FromQuery] int subjectId,
            [FromQuery] string assessmentType = "First Spell",
            [FromQuery] string? spell = "First Spell",
            [FromQuery] string? monthName = null,
            [FromQuery] int? sectionId = null)
        {
            var teacherId = GetReferenceId();
            if (teacherId == null) return Unauthorized();

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var (ok, resolvedSection, err) = await ResolveTeacherAssignmentAsync(
                teacherId.Value, classId, subjectId, yearId, sectionId);
            if (!ok) return BadRequest(new { message = err });

            string assessType = assessmentType;
            string spellName = assessType == "Monthly Test"
                ? (monthName ?? spell ?? "")
                : (spell ?? assessType);
            if (assessType == "Monthly Test" && string.IsNullOrEmpty(spellName))
                return BadRequest(new { message = "monthName is required for Monthly Test." });

            var enrollQuery = _context.EnrollmentTables
                .Include(e => e.Student)
                .Where(e => e.ClassId == classId
                    && e.AcademicYearId == yearId
                    && e.Status == "Active"
                    && e.Student.Status == "FinalApproved");

            if (resolvedSection.HasValue)
                enrollQuery = enrollQuery.Where(e => e.SectionId == resolvedSection);

            var enrollments = await enrollQuery
                .OrderBy(e => e.RollNumber).ThenBy(e => e.Student.FullName)
                .ToListAsync();

            var enrollmentIds = enrollments.Select(e => e.EnrollmentId).ToList();
            var existing = await _context.ResultTables
                .Where(r => enrollmentIds.Contains(r.EnrollmentId)
                    && r.SubjectId == subjectId
                    && r.AssessmentType == assessType)
                .ToListAsync();

            if (assessType == "Monthly Test")
                existing = existing.Where(r => r.MonthName == spellName).ToList();
            else
                existing = existing.Where(r => r.SpellName == spellName).ToList();

            var roster = enrollments.Select(e =>
            {
                var r = existing.FirstOrDefault(x => x.EnrollmentId == e.EnrollmentId);
                int obtained = r?.MarksObtained ?? 0;
                int total = r?.TotalMarks ?? 100;
                return new
                {
                    e.EnrollmentId,
                    e.Student.FullName,
                    e.RollNumber,
                    MarksObtained = obtained,
                    TotalMarks = total,
                    Grade = r?.Grade ?? CalculateGrade(obtained, total),
                    Status = r?.Status
                };
            });

            return Ok(new { SectionId = resolvedSection, AssessmentType = assessType, Spell = spellName, Students = roster });
        }

        public class ResultEntryDto
        {
            public int EnrollmentId { get; set; }
            public int MarksObtained { get; set; }
            public int TotalMarks { get; set; } = 100;
        }

        public class SubmitResultsRequest
        {
            public int ClassId { get; set; }
            public int SubjectId { get; set; }
            public string AssessmentType { get; set; } = "First Spell";
            public string? Spell { get; set; }
            public string? MonthName { get; set; }
            public int? SectionId { get; set; }
            public List<ResultEntryDto> Records { get; set; } = new();
        }

        [HttpPost("submit")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> SubmitResults([FromBody] SubmitResultsRequest request)
        {
            var teacherId = GetReferenceId();
            if (teacherId == null) return Unauthorized();
            if (request.Records.Count == 0)
                return BadRequest(new { message = "No result records provided." });

            var yearId = await _context.AcademicYearTables
                .Where(y => y.IsActive == true).Select(y => y.YearId).FirstOrDefaultAsync();

            var (ok, resolvedSection, err) = await ResolveTeacherAssignmentAsync(
                teacherId.Value, request.ClassId, request.SubjectId, yearId, request.SectionId);
            if (!ok) return BadRequest(new { message = err });

            string assessType = request.AssessmentType;
            string spellName = assessType == "Monthly Test"
                ? (request.MonthName ?? request.Spell ?? "")
                : (request.Spell ?? assessType);
            if (assessType == "Monthly Test" && string.IsNullOrEmpty(spellName))
                return BadRequest(new { message = "monthName is required for Monthly Test." });

            var validEnrollmentIds = await _context.EnrollmentTables
                .Where(e => e.ClassId == request.ClassId
                    && e.AcademicYearId == yearId
                    && e.Status == "Active"
                    && (!resolvedSection.HasValue || e.SectionId == resolvedSection))
                .Select(e => e.EnrollmentId)
                .ToListAsync();

            int saved = 0;
            foreach (var rec in request.Records)
            {
                if (!validEnrollmentIds.Contains(rec.EnrollmentId))
                    return BadRequest(new { message = $"Enrollment {rec.EnrollmentId} is not in your roster." });

                string grade = CalculateGrade(rec.MarksObtained, rec.TotalMarks);

                var existing = await _context.ResultTables.FirstOrDefaultAsync(r =>
                    r.EnrollmentId == rec.EnrollmentId
                    && r.SubjectId == request.SubjectId
                    && r.AssessmentType == assessType
                    && r.SpellName == spellName
                    && (assessType != "Monthly Test" || r.MonthName == spellName));

                if (existing != null)
                {
                    if (existing.Status == "FinalApproved")
                        return BadRequest(new { message = $"Result for enrollment {rec.EnrollmentId} is already final-approved." });

                    existing.MarksObtained = rec.MarksObtained;
                    existing.TotalMarks = rec.TotalMarks;
                    existing.Grade = grade;
                    existing.EnteredByTeacherId = teacherId.Value;
                    existing.Status = "Draft";
                }
                else
                {
                    _context.ResultTables.Add(new ResultTable
                    {
                        EnrollmentId = rec.EnrollmentId,
                        SubjectId = request.SubjectId,
                        AssessmentType = assessType,
                        SpellName = spellName,
                        MonthName = assessType == "Monthly Test" ? spellName : null,
                        MarksObtained = rec.MarksObtained,
                        TotalMarks = rec.TotalMarks,
                        Grade = grade,
                        EnteredByTeacherId = teacherId.Value,
                        Status = "Draft",
                        CreatedOn = DateTime.Now
                    });
                }
                saved++;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Results saved as Draft pending approval.", count = saved });
        }
    }
}
