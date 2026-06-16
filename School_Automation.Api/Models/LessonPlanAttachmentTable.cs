using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class LessonPlanAttachmentTable
{
    public int AttachmentId { get; set; }

    public int LessonPlanId { get; set; }

    public int? DetailId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string OriginalFileName { get; set; } = null!;

    public string OriginalStoredPath { get; set; } = null!;

    public string OriginalExtension { get; set; } = null!;

    public string PdfFileName { get; set; } = null!;

    public string PdfStoredPath { get; set; } = null!;

    public long FileSizeBytes { get; set; }

    public string? FileHash { get; set; }

    public int UploadedByUserId { get; set; }

    public DateTime UploadedOn { get; set; }

    public bool IsActive { get; set; }
}
