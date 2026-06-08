using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Automation.Api.Models;

namespace School_Automation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NoticeController : ControllerBase
    {
        private readonly SchoolContext _context;

        public NoticeController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet("active-notices")]
        public async Task<IActionResult> GetActiveNotices()
        {
            var notices = await _context.NoticeBoardTables
                .Where(n => n.IsActive == true)
                .OrderByDescending(n => n.PostedOn)
                .ToListAsync();

            var records = notices.Select(n => new
            {
                Id = n.NoticeId,
                Title = n.Title,
                Content = n.Content,
                Date = n.PostedOn?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd"),
                Type = "General" // We can determine type from Title or Content, but let's default to General
            }).ToList();

            return Ok(records);
        }
    }
}
