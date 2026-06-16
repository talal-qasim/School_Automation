/* ============================================================================
   Phase 2 Delta Migration — Sections, Registration Numbers, Fee Ledger,
   Monthly Assessments, Section-scoped Notices/Lesson Plans.

   Safe to re-run: every step is guarded with IF NOT EXISTS / IF EXISTS.
   Pairs with IMPLEMENTATION_PLAN.md and .agents/rules/03-database-architecture.md.
   Pre-req: full DB backup taken (School_Automation_predelta_*.bak).
   ============================================================================ */
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

/* ---------------------------------------------------------------------------
   1. ClassTable.ClassCode  (wing+class code used in registration numbers)
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.ClassTable', 'ClassCode') IS NULL
    ALTER TABLE dbo.ClassTable ADD ClassCode NVARCHAR(10) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Class_Code' AND object_id = OBJECT_ID('dbo.ClassTable'))
    CREATE UNIQUE INDEX UX_Class_Code ON dbo.ClassTable(ClassCode) WHERE ClassCode IS NOT NULL;
GO

/* ---------------------------------------------------------------------------
   2. StudentTable.RegistrationNumber  (permanent login username)
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.StudentTable', 'RegistrationNumber') IS NULL
    ALTER TABLE dbo.StudentTable ADD RegistrationNumber NVARCHAR(30) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Student_Reg' AND object_id = OBJECT_ID('dbo.StudentTable'))
    CREATE UNIQUE INDEX UX_Student_Reg ON dbo.StudentTable(RegistrationNumber) WHERE RegistrationNumber IS NOT NULL;
GO

/* ---------------------------------------------------------------------------
   3. SectionTable  (one incharge per section)
   --------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.SectionTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SectionTable (
        SectionID         INT IDENTITY(1,1) PRIMARY KEY,
        ClassID           INT          NOT NULL,
        SectionName       NVARCHAR(20) NOT NULL,
        InchargeTeacherID INT          NULL,
        IsActive          BIT          NOT NULL CONSTRAINT DF_Section_IsActive DEFAULT 1,
        CreatedOn         DATETIME     CONSTRAINT DF_Section_CreatedOn DEFAULT GETDATE(),
        CONSTRAINT FK_Section_Class    FOREIGN KEY (ClassID)           REFERENCES dbo.ClassTable(ClassID),
        CONSTRAINT FK_Section_Incharge FOREIGN KEY (InchargeTeacherID) REFERENCES dbo.TeacherTable(TeacherID),
        CONSTRAINT UQ_Section UNIQUE (ClassID, SectionName)
    );
    -- a teacher may be incharge of only ONE section
    CREATE UNIQUE INDEX UX_Section_OneInchargePerTeacher
        ON dbo.SectionTable(InchargeTeacherID) WHERE InchargeTeacherID IS NOT NULL;
END
GO

/* ---------------------------------------------------------------------------
   4. EnrollmentTable: SectionID + struck-off bookkeeping
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.EnrollmentTable', 'SectionID') IS NULL
    ALTER TABLE dbo.EnrollmentTable ADD SectionID INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Enrollment_Section')
    ALTER TABLE dbo.EnrollmentTable
        ADD CONSTRAINT FK_Enrollment_Section FOREIGN KEY (SectionID) REFERENCES dbo.SectionTable(SectionID);
GO
IF COL_LENGTH('dbo.EnrollmentTable', 'LeftOn') IS NULL
    ALTER TABLE dbo.EnrollmentTable ADD LeftOn DATE NULL;
GO
IF COL_LENGTH('dbo.EnrollmentTable', 'LeftReason') IS NULL
    ALTER TABLE dbo.EnrollmentTable ADD LeftReason NVARCHAR(300) NULL;
GO

/* ---------------------------------------------------------------------------
   5. TeacherAssignmentTable: SectionID (subject taught to a specific section)
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.TeacherAssignmentTable', 'SectionID') IS NULL
    ALTER TABLE dbo.TeacherAssignmentTable ADD SectionID INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_TeacherAssignment_Section')
    ALTER TABLE dbo.TeacherAssignmentTable
        ADD CONSTRAINT FK_TeacherAssignment_Section FOREIGN KEY (SectionID) REFERENCES dbo.SectionTable(SectionID);
GO
IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_TeacherAssignment_TeacherClassSubjectYear' AND parent_object_id = OBJECT_ID('dbo.TeacherAssignmentTable'))
    ALTER TABLE dbo.TeacherAssignmentTable DROP CONSTRAINT UQ_TeacherAssignment_TeacherClassSubjectYear;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_TeacherAssignment_TCSSY' AND object_id = OBJECT_ID('dbo.TeacherAssignmentTable'))
    CREATE UNIQUE INDEX UQ_TeacherAssignment_TCSSY
        ON dbo.TeacherAssignmentTable(TeacherID, ClassID, SubjectID, SectionID, YearID);
GO

/* ---------------------------------------------------------------------------
   6. FeeLedgerTable  (one charge row per enrollment per month/type)
   --------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.FeeLedgerTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FeeLedgerTable (
        LedgerID         INT IDENTITY(1,1) PRIMARY KEY,
        EnrollmentID     INT          NOT NULL,
        FeeType          NVARCHAR(20) NOT NULL CONSTRAINT DF_FeeLedger_Type DEFAULT 'Monthly',  -- Monthly | Admission
        MonthName        NVARCHAR(20) NOT NULL,
        YearLabel        NVARCHAR(10) NOT NULL,
        BaseFee          DECIMAL(10,2) NOT NULL CONSTRAINT DF_FeeLedger_Base DEFAULT 0,
        ConcessionAmount DECIMAL(10,2) NOT NULL CONSTRAINT DF_FeeLedger_Conc DEFAULT 0,
        Fine             DECIMAL(10,2) NOT NULL CONSTRAINT DF_FeeLedger_Fine DEFAULT 0,
        NetPayable       AS (BaseFee - ConcessionAmount + Fine) PERSISTED,
        AmountPaid       DECIMAL(10,2) NOT NULL CONSTRAINT DF_FeeLedger_Paid DEFAULT 0,
        Status           NVARCHAR(20) NOT NULL CONSTRAINT DF_FeeLedger_Status DEFAULT 'Pending', -- Pending | Partial | Paid
        DueDate          DATE          NULL,
        CreatedOn        DATETIME      CONSTRAINT DF_FeeLedger_Created DEFAULT GETDATE(),
        CONSTRAINT FK_FeeLedger_Enrollment FOREIGN KEY (EnrollmentID) REFERENCES dbo.EnrollmentTable(EnrollmentID),
        CONSTRAINT UQ_FeeLedger UNIQUE (EnrollmentID, FeeType, MonthName, YearLabel)
    );
END
GO

/* ---------------------------------------------------------------------------
   7. FeePaymentTable: link to ledger; allow multiple (partial) payments
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.FeePaymentTable', 'LedgerID') IS NULL
    ALTER TABLE dbo.FeePaymentTable ADD LedgerID INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_FeePayment_Ledger')
    ALTER TABLE dbo.FeePaymentTable
        ADD CONSTRAINT FK_FeePayment_Ledger FOREIGN KEY (LedgerID) REFERENCES dbo.FeeLedgerTable(LedgerID);
GO
-- remove one-payment-per-month uniqueness so partial payments are possible
IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_FeePayment' AND parent_object_id = OBJECT_ID('dbo.FeePaymentTable'))
    ALTER TABLE dbo.FeePaymentTable DROP CONSTRAINT UQ_FeePayment;
GO

/* ---------------------------------------------------------------------------
   8. ResultTable: assessment type (Monthly vs Spell) + return reason
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.ResultTable', 'AssessmentType') IS NULL
    ALTER TABLE dbo.ResultTable ADD AssessmentType NVARCHAR(20) NOT NULL CONSTRAINT DF_Result_AssessType DEFAULT 'First Spell';
GO
IF COL_LENGTH('dbo.ResultTable', 'MonthName') IS NULL
    ALTER TABLE dbo.ResultTable ADD MonthName NVARCHAR(20) NULL;
GO
IF COL_LENGTH('dbo.ResultTable', 'ReturnReason') IS NULL
    ALTER TABLE dbo.ResultTable ADD ReturnReason NVARCHAR(300) NULL;
GO
IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Result' AND parent_object_id = OBJECT_ID('dbo.ResultTable'))
    ALTER TABLE dbo.ResultTable DROP CONSTRAINT UQ_Result;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Result_Assessment' AND object_id = OBJECT_ID('dbo.ResultTable'))
    CREATE UNIQUE INDEX UQ_Result_Assessment
        ON dbo.ResultTable(EnrollmentID, SubjectID, AssessmentType, SpellName, MonthName);
GO

/* ---------------------------------------------------------------------------
   9. ResultRemarks: assessment type + month
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.ResultRemarks', 'AssessmentType') IS NULL
    ALTER TABLE dbo.ResultRemarks ADD AssessmentType NVARCHAR(20) NOT NULL CONSTRAINT DF_Remarks_AssessType DEFAULT 'First Spell';
GO
IF COL_LENGTH('dbo.ResultRemarks', 'MonthName') IS NULL
    ALTER TABLE dbo.ResultRemarks ADD MonthName NVARCHAR(20) NULL;
GO

/* ---------------------------------------------------------------------------
   10. LessonPlanTable: SectionID + return reason
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.LessonPlanTable', 'SectionID') IS NULL
    ALTER TABLE dbo.LessonPlanTable ADD SectionID INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_LessonPlan_Section')
    ALTER TABLE dbo.LessonPlanTable
        ADD CONSTRAINT FK_LessonPlan_Section FOREIGN KEY (SectionID) REFERENCES dbo.SectionTable(SectionID);
GO
IF COL_LENGTH('dbo.LessonPlanTable', 'ReturnReason') IS NULL
    ALTER TABLE dbo.LessonPlanTable ADD ReturnReason NVARCHAR(300) NULL;
GO

/* ---------------------------------------------------------------------------
   11. NoticeBoardTable: SectionID (section-specific notices)
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.NoticeBoardTable', 'SectionID') IS NULL
    ALTER TABLE dbo.NoticeBoardTable ADD SectionID INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Notice_Section')
    ALTER TABLE dbo.NoticeBoardTable
        ADD CONSTRAINT FK_Notice_Section FOREIGN KEY (SectionID) REFERENCES dbo.SectionTable(SectionID);
GO

/* ---------------------------------------------------------------------------
   12. FeeSettingsTable.SetByAdminID (audit who set fine/due day)
   --------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.FeeSettingsTable', 'SetByAdminID') IS NULL
    ALTER TABLE dbo.FeeSettingsTable ADD SetByAdminID INT NULL;
GO

/* ---------------------------------------------------------------------------
   13. Retire broken/unused FeeRecordTable (verified 0 rows)
   --------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.FeeRecordTable', 'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.FeeRecordTable)
    DROP TABLE dbo.FeeRecordTable;
GO

COMMIT TRANSACTION;
GO
PRINT 'Phase 2 delta migration completed.';
