using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace School_Automation.Api.Models;

public partial class SchoolContext : DbContext
{
    public SchoolContext(DbContextOptions<SchoolContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AcademicYearTable> AcademicYearTables { get; set; }

    public virtual DbSet<AttendanceEditLog> AttendanceEditLogs { get; set; }

    public virtual DbSet<AttendanceTable> AttendanceTables { get; set; }

    public virtual DbSet<AuditLogTable> AuditLogTables { get; set; }

    public virtual DbSet<ClassTable> ClassTables { get; set; }

    public virtual DbSet<ConcessionHistoryTable> ConcessionHistoryTables { get; set; }

    public virtual DbSet<EnrollmentTable> EnrollmentTables { get; set; }

    public virtual DbSet<ExamScheduleTable> ExamScheduleTables { get; set; }

    public virtual DbSet<ExpenseTable> ExpenseTables { get; set; }

    public virtual DbSet<FeeCollectionTable> FeeCollectionTables { get; set; }

    public virtual DbSet<FeeLedgerTable> FeeLedgerTables { get; set; }

    public virtual DbSet<FeePaymentTable> FeePaymentTables { get; set; }

    public virtual DbSet<FeeSettingsTable> FeeSettingsTables { get; set; }

    public virtual DbSet<FeeStructureTable> FeeStructureTables { get; set; }

    public virtual DbSet<LessonPlanAttachmentTable> LessonPlanAttachmentTables { get; set; }

    public virtual DbSet<LessonPlanDetailTable> LessonPlanDetailTables { get; set; }

    public virtual DbSet<LessonPlanTable> LessonPlanTables { get; set; }

    public virtual DbSet<NoticeBoardTable> NoticeBoardTables { get; set; }

    public virtual DbSet<PermissionTable> PermissionTables { get; set; }

    public virtual DbSet<PromotionHistoryTable> PromotionHistoryTables { get; set; }

    public virtual DbSet<PromotionRequestTable> PromotionRequestTables { get; set; }

    public virtual DbSet<PromotionTable> PromotionTables { get; set; }

    public virtual DbSet<ResultRemark> ResultRemarks { get; set; }

    public virtual DbSet<ResultTable> ResultTables { get; set; }

    public virtual DbSet<RoleTable> RoleTables { get; set; }

    public virtual DbSet<SalaryTable> SalaryTables { get; set; }

    public virtual DbSet<SectionTable> SectionTables { get; set; }

    public virtual DbSet<StudentTable> StudentTables { get; set; }

    public virtual DbSet<SubjectTable> SubjectTables { get; set; }

    public virtual DbSet<TeacherAssignmentTable> TeacherAssignmentTables { get; set; }

    public virtual DbSet<TeacherSalaryStructure> TeacherSalaryStructures { get; set; }

    public virtual DbSet<TeacherTable> TeacherTables { get; set; }

    public virtual DbSet<UserTable> UserTables { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AcademicYearTable>(entity =>
        {
            entity.HasKey(e => e.YearId).HasName("PK__Academic__C33A18AD883A5566");

            entity.ToTable("AcademicYearTable");

            entity.Property(e => e.YearId).HasColumnName("YearID");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.YearName).HasMaxLength(20);
        });

        modelBuilder.Entity<AttendanceEditLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Attendan__5E5499A86804CDA1");

            entity.ToTable("AttendanceEditLog");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.AttendanceId).HasColumnName("AttendanceID");
            entity.Property(e => e.EditedByTeacherId).HasColumnName("EditedByTeacherID");
            entity.Property(e => e.EditedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NewStatus).HasMaxLength(20);
            entity.Property(e => e.OldStatus).HasMaxLength(20);
            entity.Property(e => e.Reason).HasMaxLength(200);
        });

        modelBuilder.Entity<AttendanceTable>(entity =>
        {
            entity.HasKey(e => e.AttendanceId).HasName("PK_Attendance");

            entity.ToTable("AttendanceTable");

            entity.HasIndex(e => new { e.EnrollmentId, e.Date }, "UQ_Attendance").IsUnique();

            entity.Property(e => e.AttendanceId).HasColumnName("AttendanceID");
            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.LeaveReason).HasMaxLength(255);
            entity.Property(e => e.LeaveType).HasMaxLength(50);
            entity.Property(e => e.MarkedByTeacherId).HasColumnName("MarkedByTeacherID");
            entity.Property(e => e.MarkedOn)
                .HasDefaultValueSql("(getdate())", "DF_Attendance_MarkedOn")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Enrollment).WithMany(p => p.AttendanceTables)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Enrollment");

            entity.HasOne(d => d.MarkedByTeacher).WithMany(p => p.AttendanceTables)
                .HasForeignKey(d => d.MarkedByTeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Teacher");
        });

        modelBuilder.Entity<AuditLogTable>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.ToTable("AuditLogTable");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.ActionType).HasMaxLength(50);
            entity.Property(e => e.EntityId).HasColumnName("EntityID");
            entity.Property(e => e.EntityName).HasMaxLength(50);
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<ClassTable>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__ClassTab__CB1927A0E99CCC59");

            entity.ToTable("ClassTable");

            entity.HasIndex(e => e.ClassCode, "UX_Class_Code")
                .IsUnique()
                .HasFilter("([ClassCode] IS NOT NULL)");

            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.ClassCode).HasMaxLength(10);
            entity.Property(e => e.ClassName).HasMaxLength(50);
            entity.Property(e => e.NextClassId).HasColumnName("NextClassID");

            entity.HasOne(d => d.NextClass).WithMany(p => p.InverseNextClass)
                .HasForeignKey(d => d.NextClassId)
                .HasConstraintName("FK_Class_NextClass");
        });

        modelBuilder.Entity<ConcessionHistoryTable>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__Concessi__4D7B4ADDA86DA367");

            entity.ToTable("ConcessionHistoryTable");

            entity.Property(e => e.HistoryId).HasColumnName("HistoryID");
            entity.Property(e => e.ChangedByAdminId).HasColumnName("ChangedByAdminID");
            entity.Property(e => e.ChangedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.NewConcessionType).HasMaxLength(20);
            entity.Property(e => e.NewConcessionValue).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.OldConcessionType).HasMaxLength(20);
            entity.Property(e => e.OldConcessionValue).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Reason).HasMaxLength(300);
        });

        modelBuilder.Entity<EnrollmentTable>(entity =>
        {
            entity.HasKey(e => e.EnrollmentId).HasName("PK_Enrollment");

            entity.ToTable("EnrollmentTable");

            entity.HasIndex(e => new { e.StudentId, e.AcademicYearId }, "UQ_Enrollment_StudentYear").IsUnique();

            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.AcademicYearId).HasColumnName("AcademicYearID");
            entity.Property(e => e.ActualAdmissionFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ActualMonthlyFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.AdmissionFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.ConcessionOn).HasMaxLength(20);
            entity.Property(e => e.ConcessionType).HasMaxLength(20);
            entity.Property(e => e.ConcessionValue).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.EnrolledOn)
                .HasDefaultValueSql("(getdate())", "DF_Enrollment_EnrolledOn")
                .HasColumnType("datetime");
            entity.Property(e => e.LeftReason).HasMaxLength(300);
            entity.Property(e => e.MonthlyFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.RollNumber).HasMaxLength(20);
            entity.Property(e => e.Section).HasMaxLength(5);
            entity.Property(e => e.SectionId).HasColumnName("SectionID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending", "DF_Enrollment_Status");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.AcademicYear).WithMany(p => p.EnrollmentTables)
                .HasForeignKey(d => d.AcademicYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollment_Year");

            entity.HasOne(d => d.Class).WithMany(p => p.EnrollmentTables)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollment_Class");

            entity.HasOne(d => d.SectionNavigation).WithMany(p => p.EnrollmentTables)
                .HasForeignKey(d => d.SectionId)
                .HasConstraintName("FK_Enrollment_Section");

            entity.HasOne(d => d.Student).WithMany(p => p.EnrollmentTables)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollment_Student");
        });

        modelBuilder.Entity<ExamScheduleTable>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__ExamSche__9C8A5B6987C12446");

            entity.ToTable("ExamScheduleTable");

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.AcademicYearId).HasColumnName("AcademicYearID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DayName).HasMaxLength(20);
            entity.Property(e => e.SpellName).HasMaxLength(50);
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");

            entity.HasOne(d => d.AcademicYear).WithMany(p => p.ExamScheduleTables)
                .HasForeignKey(d => d.AcademicYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExamSchedule_Year");

            entity.HasOne(d => d.Class).WithMany(p => p.ExamScheduleTables)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamSched__Class__6C190EBB");

            entity.HasOne(d => d.Subject).WithMany(p => p.ExamScheduleTables)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK__ExamSched__Subje__6D0D32F4");
        });

        modelBuilder.Entity<ExpenseTable>(entity =>
        {
            entity.HasKey(e => e.ExpenseId).HasName("PK_Expense");

            entity.ToTable("ExpenseTable");

            entity.Property(e => e.ExpenseId).HasColumnName("ExpenseID");
            entity.Property(e => e.AcademicYearId).HasColumnName("AcademicYearID");
            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.RecordedByAdminId).HasColumnName("RecordedByAdminID");

            entity.HasOne(d => d.AcademicYear).WithMany(p => p.ExpenseTables)
                .HasForeignKey(d => d.AcademicYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expense_Year");

            entity.HasOne(d => d.RecordedByAdmin).WithMany(p => p.ExpenseTables)
                .HasForeignKey(d => d.RecordedByAdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expense_Admin");
        });

        modelBuilder.Entity<FeeCollectionTable>(entity =>
        {
            entity.HasKey(e => e.CollectionId).HasName("PK__FeeColle__7DE6BC242CF9D1A5");

            entity.ToTable("FeeCollectionTable");

            entity.Property(e => e.CollectionId).HasColumnName("CollectionID");
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Month).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Paid");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.Year).HasMaxLength(10);

            entity.HasOne(d => d.Student).WithMany(p => p.FeeCollectionTables)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FeeCollec__Stude__7B5B524B");
        });

        modelBuilder.Entity<FeeLedgerTable>(entity =>
        {
            entity.HasKey(e => e.LedgerId).HasName("PK__FeeLedge__AE70E0AF98D2B395");

            entity.ToTable("FeeLedgerTable");

            entity.HasIndex(e => new { e.EnrollmentId, e.FeeType, e.MonthName, e.YearLabel }, "UQ_FeeLedger").IsUnique();

            entity.Property(e => e.LedgerId).HasColumnName("LedgerID");
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.BaseFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ConcessionAmount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())", "DF_FeeLedger_Created")
                .HasColumnType("datetime");
            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.FeeType)
                .HasMaxLength(20)
                .HasDefaultValue("Monthly", "DF_FeeLedger_Type");
            entity.Property(e => e.Fine).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.MonthName).HasMaxLength(20);
            entity.Property(e => e.NetPayable)
                .HasComputedColumnSql("(([BaseFee]-[ConcessionAmount])+[Fine])", true)
                .HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending", "DF_FeeLedger_Status");
            entity.Property(e => e.YearLabel).HasMaxLength(10);

            entity.HasOne(d => d.Enrollment).WithMany(p => p.FeeLedgerTables)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeeLedger_Enrollment");
        });

        modelBuilder.Entity<FeePaymentTable>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK_FeePayment");

            entity.ToTable("FeePaymentTable");

            entity.HasIndex(e => e.ReceiptNumber, "UQ_FeePayment_Receipt").IsUnique();

            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CollectedByAdminId).HasColumnName("CollectedByAdminID");
            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.LedgerId).HasColumnName("LedgerID");
            entity.Property(e => e.Month).HasMaxLength(20);
            entity.Property(e => e.ReceiptNumber).HasMaxLength(30);
            entity.Property(e => e.Year).HasMaxLength(10);

            entity.HasOne(d => d.CollectedByAdmin).WithMany(p => p.FeePaymentTables)
                .HasForeignKey(d => d.CollectedByAdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeePayment_Admin");

            entity.HasOne(d => d.Enrollment).WithMany(p => p.FeePaymentTables)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeePayment_Enrollment");

            entity.HasOne(d => d.Ledger).WithMany(p => p.FeePaymentTables)
                .HasForeignKey(d => d.LedgerId)
                .HasConstraintName("FK_FeePayment_Ledger");
        });

        modelBuilder.Entity<FeeSettingsTable>(entity =>
        {
            entity.HasKey(e => e.SettingId).HasName("PK__FeeSetti__54372AFD88856B6B");

            entity.ToTable("FeeSettingsTable");

            entity.Property(e => e.SettingId).HasColumnName("SettingID");
            entity.Property(e => e.DueDay).HasDefaultValue(10);
            entity.Property(e => e.FineAmount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SetByAdminId).HasColumnName("SetByAdminID");
            entity.Property(e => e.UpdatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.YearId).HasColumnName("YearID");

            entity.HasOne(d => d.Year).WithMany(p => p.FeeSettingsTables)
                .HasForeignKey(d => d.YearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FeeSettin__YearI__6FB49575");
        });

        modelBuilder.Entity<FeeStructureTable>(entity =>
        {
            entity.HasKey(e => e.FeeId).HasName("PK__FeeStruc__B387B20932AFD26F");

            entity.ToTable("FeeStructureTable");

            entity.Property(e => e.FeeId).HasColumnName("FeeID");
            entity.Property(e => e.AdmissionFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.MonthlyFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.YearId).HasColumnName("YearID");

            entity.HasOne(d => d.Class).WithMany(p => p.FeeStructureTables)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FeeStruct__Class__75A278F5");

            entity.HasOne(d => d.Year).WithMany(p => p.FeeStructureTables)
                .HasForeignKey(d => d.YearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FeeStruct__YearI__76969D2E");
        });

        modelBuilder.Entity<LessonPlanAttachmentTable>(entity =>
        {
            entity.HasKey(e => e.AttachmentId).HasName("PK__LessonPl__442C64DE6E781933");

            entity.ToTable("LessonPlanAttachmentTable");

            entity.Property(e => e.AttachmentId).HasColumnName("AttachmentID");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DetailId).HasColumnName("DetailID");
            entity.Property(e => e.FileHash).HasMaxLength(128);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LessonPlanId).HasColumnName("LessonPlanID");
            entity.Property(e => e.OriginalExtension).HasMaxLength(20);
            entity.Property(e => e.OriginalFileName).HasMaxLength(255);
            entity.Property(e => e.OriginalStoredPath).HasMaxLength(500);
            entity.Property(e => e.PdfFileName).HasMaxLength(255);
            entity.Property(e => e.PdfStoredPath).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(150);
            entity.Property(e => e.UploadedByUserId).HasColumnName("UploadedByUserID");
            entity.Property(e => e.UploadedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<LessonPlanDetailTable>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__LessonPl__135C314DE3E51342");

            entity.ToTable("LessonPlanDetailTable");

            entity.Property(e => e.DetailId).HasColumnName("DetailID");
            entity.Property(e => e.CompletionNotes).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.LessonPlanId).HasColumnName("LessonPlanID");
            entity.Property(e => e.ProgressStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Planned");
            entity.Property(e => e.Topic).HasMaxLength(200);

            entity.HasOne(d => d.LessonPlan).WithMany(p => p.LessonPlanDetailTables)
                .HasForeignKey(d => d.LessonPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LessonPla__Lesso__1EA48E88");
        });

        modelBuilder.Entity<LessonPlanTable>(entity =>
        {
            entity.HasKey(e => e.LessonPlanId).HasName("PK__LessonPl__0229AF7D2F477671");

            entity.ToTable("LessonPlanTable");

            entity.Property(e => e.LessonPlanId).HasColumnName("LessonPlanID");
            entity.Property(e => e.AdminApprovedOn).HasColumnType("datetime");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FilePath).HasMaxLength(500);
            entity.Property(e => e.InchargeApprovedOn).HasColumnType("datetime");
            entity.Property(e => e.Month).HasMaxLength(20);
            entity.Property(e => e.ReturnReason).HasMaxLength(300);
            entity.Property(e => e.SectionId).HasColumnName("SectionID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.Year).HasMaxLength(10);

            entity.HasOne(d => d.Class).WithMany(p => p.LessonPlanTables)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LessonPla__Class__1AD3FDA4");

            entity.HasOne(d => d.Section).WithMany(p => p.LessonPlanTables)
                .HasForeignKey(d => d.SectionId)
                .HasConstraintName("FK_LessonPlan_Section");

            entity.HasOne(d => d.Subject).WithMany(p => p.LessonPlanTables)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LessonPla__Subje__1BC821DD");

            entity.HasOne(d => d.Teacher).WithMany(p => p.LessonPlanTables)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LessonPla__Teach__19DFD96B");
        });

        modelBuilder.Entity<NoticeBoardTable>(entity =>
        {
            entity.HasKey(e => e.NoticeId).HasName("PK__NoticeBo__CE83CB85D1D6C5AE");

            entity.ToTable("NoticeBoardTable");

            entity.Property(e => e.NoticeId).HasColumnName("NoticeID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.Content).HasMaxLength(1000);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NoticeType).HasMaxLength(20);
            entity.Property(e => e.PostedById).HasColumnName("PostedByID");
            entity.Property(e => e.PostedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SectionId).HasColumnName("SectionID");
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Section).WithMany(p => p.NoticeBoardTables)
                .HasForeignKey(d => d.SectionId)
                .HasConstraintName("FK_Notice_Section");
        });

        modelBuilder.Entity<PermissionTable>(entity =>
        {
            entity.HasKey(e => e.PermissionId);

            entity.ToTable("PermissionTable");

            entity.HasIndex(e => e.PermissionName, "UQ__Permissi__0FFDA3575ADC1C09").IsUnique();

            entity.Property(e => e.PermissionId).HasColumnName("PermissionID");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.PermissionName).HasMaxLength(100);
        });

        modelBuilder.Entity<PromotionHistoryTable>(entity =>
        {
            entity.HasKey(e => e.PromotionId).HasName("PK__Promotio__52C42F2F0EC0AD5A");

            entity.ToTable("PromotionHistoryTable");

            entity.Property(e => e.PromotionId).HasColumnName("PromotionID");
            entity.Property(e => e.FromClassId).HasColumnName("FromClassID");
            entity.Property(e => e.FromYearId).HasColumnName("FromYearID");
            entity.Property(e => e.OverrideReason).HasMaxLength(300);
            entity.Property(e => e.PromotedByAdminId).HasColumnName("PromotedByAdminID");
            entity.Property(e => e.PromotedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PromotionStatus).HasMaxLength(20);
            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.ToClassId).HasColumnName("ToClassID");
            entity.Property(e => e.ToYearId).HasColumnName("ToYearID");

            entity.HasOne(d => d.FromClass).WithMany(p => p.PromotionHistoryTableFromClasses)
                .HasForeignKey(d => d.FromClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Promotion__FromC__1B9317B3");

            entity.HasOne(d => d.Student).WithMany(p => p.PromotionHistoryTables)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Promotion__Stude__1A9EF37A");

            entity.HasOne(d => d.ToClass).WithMany(p => p.PromotionHistoryTableToClasses)
                .HasForeignKey(d => d.ToClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Promotion__ToCla__1C873BEC");
        });

        modelBuilder.Entity<PromotionRequestTable>(entity =>
        {
            entity.HasKey(e => e.PromotionId).HasName("PK__Promotio__52C42F2F50D0D6C1");

            entity.ToTable("PromotionRequestTable");

            entity.Property(e => e.PromotionId).HasColumnName("PromotionID");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CurrentClassId).HasColumnName("CurrentClassID");
            entity.Property(e => e.ProposedClassId).HasColumnName("ProposedClassID");
            entity.Property(e => e.Remarks).HasMaxLength(300);
            entity.Property(e => e.RequestedByTeacherId).HasColumnName("RequestedByTeacherID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.CurrentClass).WithMany(p => p.PromotionRequestTableCurrentClasses)
                .HasForeignKey(d => d.CurrentClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Promotion__Curre__123EB7A3");

            entity.HasOne(d => d.ProposedClass).WithMany(p => p.PromotionRequestTableProposedClasses)
                .HasForeignKey(d => d.ProposedClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Promotion__Propo__1332DBDC");

            entity.HasOne(d => d.RequestedByTeacher).WithMany(p => p.PromotionRequestTables)
                .HasForeignKey(d => d.RequestedByTeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Promotion__Reque__14270015");

            entity.HasOne(d => d.Student).WithMany(p => p.PromotionRequestTables)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Promotion__Stude__114A936A");
        });

        modelBuilder.Entity<PromotionTable>(entity =>
        {
            entity.HasKey(e => e.PromotionId).HasName("PK_Promotion");

            entity.ToTable("PromotionTable");

            entity.Property(e => e.PromotionId).HasColumnName("PromotionID");
            entity.Property(e => e.AcademicYearId).HasColumnName("AcademicYearID");
            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.FromClassId).HasColumnName("FromClassID");
            entity.Property(e => e.PromotedByAdminId).HasColumnName("PromotedByAdminID");
            entity.Property(e => e.PromotedOn)
                .HasDefaultValueSql("(getdate())", "DF_Promotion_PromotedOn")
                .HasColumnType("datetime");
            entity.Property(e => e.ToClassId).HasColumnName("ToClassID");

            entity.HasOne(d => d.AcademicYear).WithMany(p => p.PromotionTables)
                .HasForeignKey(d => d.AcademicYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Promotion_Year");

            entity.HasOne(d => d.Enrollment).WithMany(p => p.PromotionTables)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Promotion_Enrollment");

            entity.HasOne(d => d.FromClass).WithMany(p => p.PromotionTableFromClasses)
                .HasForeignKey(d => d.FromClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Promotion_FromClass");

            entity.HasOne(d => d.PromotedByAdmin).WithMany(p => p.PromotionTables)
                .HasForeignKey(d => d.PromotedByAdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Promotion_Admin");

            entity.HasOne(d => d.ToClass).WithMany(p => p.PromotionTableToClasses)
                .HasForeignKey(d => d.ToClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Promotion_ToClass");
        });

        modelBuilder.Entity<ResultRemark>(entity =>
        {
            entity.HasKey(e => e.RemarkId).HasName("PK__ResultRe__A115CD3112204C20");

            entity.Property(e => e.RemarkId).HasColumnName("RemarkID");
            entity.Property(e => e.AddedByTeacherId).HasColumnName("AddedByTeacherID");
            entity.Property(e => e.AddedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.AssessmentType)
                .HasMaxLength(20)
                .HasDefaultValue("First Spell", "DF_Remarks_AssessType");
            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.MonthName).HasMaxLength(20);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.SpellName).HasMaxLength(50);

            entity.HasOne(d => d.Enrollment).WithMany(p => p.ResultRemarks)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ResultRem__Enrol__16CE6296");
        });

        modelBuilder.Entity<ResultTable>(entity =>
        {
            entity.HasKey(e => e.ResultId).HasName("PK_Result");

            entity.ToTable("ResultTable");

            entity.HasIndex(e => new { e.EnrollmentId, e.SubjectId, e.AssessmentType, e.SpellName, e.MonthName }, "UQ_Result_Assessment").IsUnique();

            entity.Property(e => e.ResultId).HasColumnName("ResultID");
            entity.Property(e => e.AdminApprovedOn).HasColumnType("datetime");
            entity.Property(e => e.ApprovedByAdminId).HasColumnName("ApprovedByAdminID");
            entity.Property(e => e.AssessmentType)
                .HasMaxLength(20)
                .HasDefaultValue("First Spell", "DF_Result_AssessType");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())", "DF_Result_CreatedOn")
                .HasColumnType("datetime");
            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.EnteredByTeacherId).HasColumnName("EnteredByTeacherID");
            entity.Property(e => e.Grade).HasMaxLength(5);
            entity.Property(e => e.InchargeApprovedOn).HasColumnType("datetime");
            entity.Property(e => e.MonthName).HasMaxLength(20);
            entity.Property(e => e.ReturnReason).HasMaxLength(300);
            entity.Property(e => e.SpellName).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending", "DF_Result_Status");
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");

            entity.HasOne(d => d.ApprovedByAdmin).WithMany(p => p.ResultTables)
                .HasForeignKey(d => d.ApprovedByAdminId)
                .HasConstraintName("FK_Result_Admin");

            entity.HasOne(d => d.Enrollment).WithMany(p => p.ResultTables)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Result_Enrollment");

            entity.HasOne(d => d.EnteredByTeacher).WithMany(p => p.ResultTables)
                .HasForeignKey(d => d.EnteredByTeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Result_Teacher");

            entity.HasOne(d => d.Subject).WithMany(p => p.ResultTables)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Result_Subject");
        });

        modelBuilder.Entity<RoleTable>(entity =>
        {
            entity.HasKey(e => e.RoleId);

            entity.ToTable("RoleTable");

            entity.HasIndex(e => e.RoleName, "UQ__RoleTabl__8A2B616029CBED18").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.RoleName).HasMaxLength(50);

            entity.HasMany(d => d.Permissions).WithMany(p => p.Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "RolePermissionTable",
                    r => r.HasOne<PermissionTable>().WithMany()
                        .HasForeignKey("PermissionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RolePermission_Permission"),
                    l => l.HasOne<RoleTable>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RolePermission_Role"),
                    j =>
                    {
                        j.HasKey("RoleId", "PermissionId");
                        j.ToTable("RolePermissionTable");
                        j.IndexerProperty<int>("RoleId").HasColumnName("RoleID");
                        j.IndexerProperty<int>("PermissionId").HasColumnName("PermissionID");
                    });
        });

        modelBuilder.Entity<SalaryTable>(entity =>
        {
            entity.HasKey(e => e.SalaryId).HasName("PK_Salary");

            entity.ToTable("SalaryTable");

            entity.HasIndex(e => new { e.TeacherId, e.Month, e.Year }, "UQ_Salary").IsUnique();

            entity.HasIndex(e => e.SlipNumber, "UQ_Salary_Slip").IsUnique();

            entity.Property(e => e.SalaryId).HasColumnName("SalaryID");
            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Month).HasMaxLength(20);
            entity.Property(e => e.PaidByAdminId).HasColumnName("PaidByAdminID");
            entity.Property(e => e.SlipNumber).HasMaxLength(30);
            entity.Property(e => e.StructureId).HasColumnName("StructureID");
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.Year).HasMaxLength(10);

            entity.HasOne(d => d.PaidByAdmin).WithMany(p => p.SalaryTables)
                .HasForeignKey(d => d.PaidByAdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Salary_Admin");

            entity.HasOne(d => d.Structure).WithMany(p => p.SalaryTables)
                .HasForeignKey(d => d.StructureId)
                .HasConstraintName("FK__SalaryTab__Struc__22401542");

            entity.HasOne(d => d.Teacher).WithMany(p => p.SalaryTables)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Salary_Teacher");
        });

        modelBuilder.Entity<SectionTable>(entity =>
        {
            entity.HasKey(e => e.SectionId).HasName("PK__SectionT__80EF0892AA2142A9");

            entity.ToTable("SectionTable");

            entity.HasIndex(e => new { e.ClassId, e.SectionName }, "UQ_Section").IsUnique();

            entity.HasIndex(e => e.InchargeTeacherId, "UX_Section_OneInchargePerTeacher")
                .IsUnique()
                .HasFilter("([InchargeTeacherID] IS NOT NULL)");

            entity.Property(e => e.SectionId).HasColumnName("SectionID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())", "DF_Section_CreatedOn")
                .HasColumnType("datetime");
            entity.Property(e => e.InchargeTeacherId).HasColumnName("InchargeTeacherID");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Section_IsActive");
            entity.Property(e => e.SectionName).HasMaxLength(20);

            entity.HasOne(d => d.Class).WithMany(p => p.SectionTables)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Section_Class");

            entity.HasOne(d => d.InchargeTeacher).WithOne(p => p.SectionTable)
                .HasForeignKey<SectionTable>(d => d.InchargeTeacherId)
                .HasConstraintName("FK_Section_Incharge");
        });

        modelBuilder.Entity<StudentTable>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__StudentT__32C52A79C80C78A6");

            entity.ToTable("StudentTable");

            entity.HasIndex(e => e.RegistrationNumber, "UX_Student_Reg")
                .IsUnique()
                .HasFilter("([RegistrationNumber] IS NOT NULL)");

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.AcademicYear).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.Bform)
                .HasMaxLength(20)
                .HasColumnName("BForm");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FatherName).HasMaxLength(100);
            entity.Property(e => e.FatherOccupation).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PhotoPath).HasMaxLength(300);
            entity.Property(e => e.RegisteredOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RegistrationNumber).HasMaxLength(30);
            entity.Property(e => e.RollNumber).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.StudentType)
                .HasMaxLength(20)
                .HasDefaultValue("Physical", "DF_Student_StudentType");
        });

        modelBuilder.Entity<SubjectTable>(entity =>
        {
            entity.HasKey(e => e.SubjectId).HasName("PK__SubjectT__AC1BA388F9429DFF");

            entity.ToTable("SubjectTable");

            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.SubjectName).HasMaxLength(100);

            entity.HasOne(d => d.Class).WithMany(p => p.SubjectTables)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SubjectTa__Class__571DF1D5");
        });

        modelBuilder.Entity<TeacherAssignmentTable>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__TeacherA__32499E5747298AA6");

            entity.ToTable("TeacherAssignmentTable");

            entity.HasIndex(e => new { e.TeacherId, e.ClassId, e.SubjectId, e.SectionId, e.YearId }, "UQ_TeacherAssignment_TCSSY").IsUnique();

            entity.Property(e => e.AssignmentId).HasColumnName("AssignmentID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.SectionId).HasColumnName("SectionID");
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.YearId).HasColumnName("YearID");

            entity.HasOne(d => d.Class).WithMany(p => p.TeacherAssignmentTables)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TeacherAs__Class__5FB337D6");

            entity.HasOne(d => d.Section).WithMany(p => p.TeacherAssignmentTables)
                .HasForeignKey(d => d.SectionId)
                .HasConstraintName("FK_TeacherAssignment_Section");

            entity.HasOne(d => d.Subject).WithMany(p => p.TeacherAssignmentTables)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TeacherAs__Subje__60A75C0F");

            entity.HasOne(d => d.Teacher).WithMany(p => p.TeacherAssignmentTables)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TeacherAs__Teach__5EBF139D");

            entity.HasOne(d => d.Year).WithMany(p => p.TeacherAssignmentTables)
                .HasForeignKey(d => d.YearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeacherAssignment_Year");
        });

        modelBuilder.Entity<TeacherSalaryStructure>(entity =>
        {
            entity.HasKey(e => e.StructureId).HasName("PK__TeacherS__4A1C074BF0B7D5EA");

            entity.ToTable("TeacherSalaryStructure");

            entity.Property(e => e.StructureId).HasColumnName("StructureID");
            entity.Property(e => e.BaseSalary).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SetByAdminId).HasColumnName("SetByAdminID");
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");

            entity.HasOne(d => d.Teacher).WithMany(p => p.TeacherSalaryStructures)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TeacherSa__Teach__11158940");
        });

        modelBuilder.Entity<TeacherTable>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PK__TeacherT__EDF259446709734C");

            entity.ToTable("TeacherTable");

            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.Cnic)
                .HasMaxLength(20)
                .HasColumnName("CNIC");
            entity.Property(e => e.Cvpath)
                .HasMaxLength(300)
                .HasColumnName("CVPath");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FatherName).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.InchargeClassId).HasColumnName("InchargeClassID");
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.PreviousSchool).HasMaxLength(200);
            entity.Property(e => e.Qualification).HasMaxLength(50);
            entity.Property(e => e.RegisteredOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.SubjectSpecialization)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.InchargeClass).WithMany(p => p.TeacherTables)
                .HasForeignKey(d => d.InchargeClassId)
                .HasConstraintName("FK__TeacherTa__Incha__1D7B6025");
        });

        modelBuilder.Entity<UserTable>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__UserTabl__1788CCAC61CEB121");

            entity.ToTable("UserTable");

            entity.HasIndex(e => e.Username, "UQ__UserTabl__536C85E4BE67F970").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsFirstLogin).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.ReferenceId).HasColumnName("ReferenceID");
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRoleTable",
                    r => r.HasOne<RoleTable>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_Role"),
                    l => l.HasOne<UserTable>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_User"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("UserRoleTable");
                        j.IndexerProperty<int>("UserId").HasColumnName("UserID");
                        j.IndexerProperty<int>("RoleId").HasColumnName("RoleID");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
