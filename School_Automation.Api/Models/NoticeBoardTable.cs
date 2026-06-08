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
}
