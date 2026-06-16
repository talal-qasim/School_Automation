using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class NoticeBoardTable
{
    public int NoticeId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public DateTime? PostedOn { get; set; }

    public bool? IsActive { get; set; }

    public string? NoticeType { get; set; }

    public int? ClassId { get; set; }

    public int? SubjectId { get; set; }

    public int? PostedById { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public int? SectionId { get; set; }

    public virtual SectionTable? Section { get; set; }
}
