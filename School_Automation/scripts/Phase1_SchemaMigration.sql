/*
  School Automation — Phase 1 Schema Migration (idempotent)
  Run in SSMS or: sqlcmd -S LAPTOP-8NP4ITT7 -d School_Automation -E -i Phase1_SchemaMigration.sql -C
  Step 1.7 (DROP ClassID) is in Phase1_Step1_7_DropClassID.sql — run AFTER WPF Phase 2 is deployed.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

PRINT '=== Phase 1.1: ClassTable promotion columns ===';
IF COL_LENGTH('dbo.ClassTable', 'SortOrder') IS NULL
    ALTER TABLE dbo.ClassTable ADD SortOrder INT NULL;

IF COL_LENGTH('dbo.ClassTable', 'NextClassID') IS NULL
BEGIN
    ALTER TABLE dbo.ClassTable ADD NextClassID INT NULL;
    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Class_NextClass')
        ALTER TABLE dbo.ClassTable
        ADD CONSTRAINT FK_Class_NextClass
            FOREIGN KEY (NextClassID) REFERENCES dbo.ClassTable(ClassID);
END;
GO

IF COL_LENGTH('dbo.ClassTable', 'SortOrder') IS NOT NULL
    UPDATE dbo.ClassTable SET SortOrder = ClassID WHERE SortOrder IS NULL;
GO

PRINT '=== Phase 1.2: StudentTable.StudentType ===';
IF COL_LENGTH('dbo.StudentTable', 'StudentType') IS NULL
BEGIN
    ALTER TABLE dbo.StudentTable
    ADD StudentType NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Student_StudentType DEFAULT 'Physical';
END;
GO

PRINT '=== Phase 1.3: EnrollmentTable ===';
IF OBJECT_ID('dbo.EnrollmentTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EnrollmentTable (
        EnrollmentID     INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Enrollment PRIMARY KEY,
        StudentID          INT NOT NULL
            CONSTRAINT FK_Enrollment_Student REFERENCES dbo.StudentTable(StudentID),
        ClassID            INT NOT NULL
            CONSTRAINT FK_Enrollment_Class REFERENCES dbo.ClassTable(ClassID),
        AcademicYearID     INT NOT NULL
            CONSTRAINT FK_Enrollment_Year REFERENCES dbo.AcademicYearTable(YearID),
        RollNumber         NVARCHAR(20) NULL,
        AdmissionFee       DECIMAL(10,2) NOT NULL
            CONSTRAINT DF_Enrollment_AdmissionFee DEFAULT 0,
        MonthlyFee         DECIMAL(10,2) NOT NULL
            CONSTRAINT DF_Enrollment_MonthlyFee DEFAULT 0,
        Section            NVARCHAR(5) NULL,
        Status             NVARCHAR(20) NOT NULL
            CONSTRAINT DF_Enrollment_Status DEFAULT 'Pending',
        EnrolledOn         DATETIME NOT NULL
            CONSTRAINT DF_Enrollment_EnrolledOn DEFAULT GETDATE(),
        CONSTRAINT UQ_Enrollment_StudentYear UNIQUE (StudentID, AcademicYearID)
    );
END;
GO

PRINT '=== Phase 1.4: Backfill EnrollmentTable ===';
DECLARE @ActiveYearID INT = (
    SELECT TOP 1 YearID FROM dbo.AcademicYearTable WHERE IsActive = 1 ORDER BY YearID
);

IF @ActiveYearID IS NULL
BEGIN
  IF NOT EXISTS (SELECT 1 FROM dbo.AcademicYearTable)
  BEGIN
    INSERT INTO dbo.AcademicYearTable (YearName, StartDate, EndDate, IsActive)
    VALUES (N'2025-2026', '2025-04-01', '2026-03-31', 1);
    SET @ActiveYearID = SCOPE_IDENTITY();
    PRINT 'Inserted default active academic year.';
  END
  ELSE
  BEGIN
    UPDATE TOP (1) dbo.AcademicYearTable SET IsActive = 1
    WHERE YearID = (SELECT TOP 1 YearID FROM dbo.AcademicYearTable ORDER BY YearID);
    SET @ActiveYearID = (SELECT TOP 1 YearID FROM dbo.AcademicYearTable WHERE IsActive = 1);
    PRINT 'Activated first academic year.';
  END
END

IF COL_LENGTH('dbo.StudentTable', 'ClassID') IS NOT NULL
BEGIN
    INSERT INTO dbo.EnrollmentTable (StudentID, ClassID, AcademicYearID, Status)
    SELECT s.StudentID, s.ClassID, @ActiveYearID,
        CASE s.Status
            WHEN 'Approved' THEN 'Active'
            WHEN 'Pending'  THEN 'Pending'
            ELSE 'Rejected'
        END
    FROM dbo.StudentTable s
    WHERE s.ClassID IS NOT NULL
      AND NOT EXISTS (
          SELECT 1 FROM dbo.EnrollmentTable e
          WHERE e.StudentID = s.StudentID AND e.AcademicYearID = @ActiveYearID
      );
    PRINT 'Backfill rows inserted: ' + CAST(@@ROWCOUNT AS VARCHAR(20));
END
GO

PRINT '=== Phase 1.5: ExamScheduleTable.AcademicYearID, UserTable.Email ===';
IF COL_LENGTH('dbo.ExamScheduleTable', 'AcademicYearID') IS NULL
BEGIN
    ALTER TABLE dbo.ExamScheduleTable
    ADD AcademicYearID INT NULL
        CONSTRAINT FK_ExamSchedule_Year REFERENCES dbo.AcademicYearTable(YearID);
END;

IF COL_LENGTH('dbo.UserTable', 'Email') IS NULL
    ALTER TABLE dbo.UserTable ADD Email NVARCHAR(100) NULL;
GO

DECLARE @ActiveYearID2 INT = (
    SELECT TOP 1 YearID FROM dbo.AcademicYearTable WHERE IsActive = 1 ORDER BY YearID
);
IF @ActiveYearID2 IS NULL
    SET @ActiveYearID2 = (SELECT TOP 1 YearID FROM dbo.AcademicYearTable ORDER BY YearID);

IF COL_LENGTH('dbo.ExamScheduleTable', 'AcademicYearID') IS NOT NULL
BEGIN
    UPDATE dbo.ExamScheduleTable
    SET AcademicYearID = @ActiveYearID2
    WHERE AcademicYearID IS NULL;

    IF EXISTS (
        SELECT 1 FROM sys.columns c
        JOIN sys.tables t ON c.object_id = t.object_id
        WHERE t.name = 'ExamScheduleTable' AND c.name = 'AcademicYearID' AND c.is_nullable = 1
    )
    BEGIN
        ALTER TABLE dbo.ExamScheduleTable
        ALTER COLUMN AcademicYearID INT NOT NULL;
    END;
END;
GO

PRINT '=== Phase 1.5b: TeacherAssignmentTable.YearID ===';
DECLARE @ActiveYearID3 INT = (
    SELECT TOP 1 YearID FROM dbo.AcademicYearTable WHERE IsActive = 1 ORDER BY YearID
);

IF @ActiveYearID3 IS NULL
    SET @ActiveYearID3 = (SELECT TOP 1 YearID FROM dbo.AcademicYearTable ORDER BY YearID);

IF OBJECT_ID('dbo.TeacherAssignmentTable', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.TeacherAssignmentTable', 'YearID') IS NULL
    BEGIN
        ALTER TABLE dbo.TeacherAssignmentTable ADD YearID INT NULL;
        PRINT 'Added TeacherAssignmentTable.YearID.';
    END;

    IF @ActiveYearID3 IS NOT NULL
    BEGIN
        EXEC sp_executesql
            N'UPDATE dbo.TeacherAssignmentTable
              SET YearID = @ActiveYearID
              WHERE YearID IS NULL;',
            N'@ActiveYearID INT',
            @ActiveYearID3;
    END;

    DECLARE @TeacherAssignmentNullYears INT = 0;
    IF COL_LENGTH('dbo.TeacherAssignmentTable', 'YearID') IS NOT NULL
    BEGIN
        EXEC sp_executesql
            N'SELECT @NullYears = COUNT(*)
              FROM dbo.TeacherAssignmentTable
              WHERE YearID IS NULL;',
            N'@NullYears INT OUTPUT',
            @TeacherAssignmentNullYears OUTPUT;
    END;

    IF @TeacherAssignmentNullYears = 0
       AND EXISTS (
           SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID('dbo.TeacherAssignmentTable')
             AND name = 'YearID'
             AND is_nullable = 1
       )
    BEGIN
        EXEC sp_executesql N'ALTER TABLE dbo.TeacherAssignmentTable ALTER COLUMN YearID INT NOT NULL;';
    END;

    IF COL_LENGTH('dbo.TeacherAssignmentTable', 'YearID') IS NOT NULL
       AND NOT EXISTS (
           SELECT 1 FROM sys.foreign_keys
           WHERE name = 'FK_TeacherAssignment_Year'
             AND parent_object_id = OBJECT_ID('dbo.TeacherAssignmentTable')
       )
    BEGIN
        ALTER TABLE dbo.TeacherAssignmentTable
        ADD CONSTRAINT FK_TeacherAssignment_Year
            FOREIGN KEY (YearID) REFERENCES dbo.AcademicYearTable(YearID);
    END;

    IF COL_LENGTH('dbo.TeacherAssignmentTable', 'YearID') IS NOT NULL
       AND NOT EXISTS (
           SELECT 1 FROM sys.key_constraints
           WHERE name = 'UQ_TeacherAssignment_TeacherClassSubjectYear'
             AND parent_object_id = OBJECT_ID('dbo.TeacherAssignmentTable')
       )
    BEGIN
        DECLARE @TeacherAssignmentDuplicates INT = 0;
        EXEC sp_executesql
            N'SELECT @Duplicates = COUNT(*)
              FROM (
                  SELECT TeacherID, ClassID, SubjectID, YearID
                  FROM dbo.TeacherAssignmentTable
                  GROUP BY TeacherID, ClassID, SubjectID, YearID
                  HAVING COUNT(*) > 1
              ) d;',
            N'@Duplicates INT OUTPUT',
            @TeacherAssignmentDuplicates OUTPUT;

        IF @TeacherAssignmentDuplicates = 0
        BEGIN
            ALTER TABLE dbo.TeacherAssignmentTable
            ADD CONSTRAINT UQ_TeacherAssignment_TeacherClassSubjectYear
                UNIQUE (TeacherID, ClassID, SubjectID, YearID);
        END;
    END;
END;
GO

PRINT '=== Phase 1.6: Operational tables ===';

IF OBJECT_ID('dbo.AttendanceTable', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.AttendanceTable', 'EnrollmentID') IS NULL
    DROP TABLE dbo.AttendanceTable;

IF OBJECT_ID('dbo.AttendanceTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AttendanceTable (
        AttendanceID        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Attendance PRIMARY KEY,
        EnrollmentID        INT NOT NULL CONSTRAINT FK_Attendance_Enrollment REFERENCES dbo.EnrollmentTable(EnrollmentID),
        [Date]              DATE NOT NULL,
        Status              NVARCHAR(20) NOT NULL,
        MarkedByTeacherID   INT NOT NULL CONSTRAINT FK_Attendance_Teacher REFERENCES dbo.TeacherTable(TeacherID),
        MarkedOn            DATETIME NOT NULL CONSTRAINT DF_Attendance_MarkedOn DEFAULT GETDATE(),
        CONSTRAINT UQ_Attendance UNIQUE (EnrollmentID, [Date])
    );
END;

IF OBJECT_ID('dbo.ResultTable', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.ResultTable', 'EnrollmentID') IS NULL
    DROP TABLE dbo.ResultTable;

IF OBJECT_ID('dbo.ResultTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ResultTable (
        ResultID                INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Result PRIMARY KEY,
        EnrollmentID            INT NOT NULL CONSTRAINT FK_Result_Enrollment REFERENCES dbo.EnrollmentTable(EnrollmentID),
        SubjectID               INT NOT NULL CONSTRAINT FK_Result_Subject REFERENCES dbo.SubjectTable(SubjectID),
        SpellName               NVARCHAR(50) NOT NULL,
        MarksObtained           INT NOT NULL,
        TotalMarks              INT NOT NULL,
        Grade                   NVARCHAR(5) NOT NULL,
        EnteredByTeacherID      INT NOT NULL CONSTRAINT FK_Result_Teacher REFERENCES dbo.TeacherTable(TeacherID),
        ApprovedByAdminID       INT NULL CONSTRAINT FK_Result_Admin REFERENCES dbo.UserTable(UserID),
        Status                  NVARCHAR(20) NOT NULL CONSTRAINT DF_Result_Status DEFAULT 'Pending',
        CreatedOn               DATETIME NOT NULL CONSTRAINT DF_Result_CreatedOn DEFAULT GETDATE(),
        CONSTRAINT UQ_Result UNIQUE (EnrollmentID, SubjectID, SpellName)
    );
END;

IF OBJECT_ID('dbo.FeePaymentTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FeePaymentTable (
        PaymentID           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FeePayment PRIMARY KEY,
        EnrollmentID        INT NOT NULL CONSTRAINT FK_FeePayment_Enrollment REFERENCES dbo.EnrollmentTable(EnrollmentID),
        [Month]             NVARCHAR(20) NOT NULL,
        [Year]              NVARCHAR(10) NOT NULL,
        AmountPaid          DECIMAL(10,2) NOT NULL,
        PaymentDate         DATE NOT NULL,
        ReceiptNumber       NVARCHAR(30) NOT NULL,
        CollectedByAdminID  INT NOT NULL CONSTRAINT FK_FeePayment_Admin REFERENCES dbo.UserTable(UserID),
        CONSTRAINT UQ_FeePayment UNIQUE (EnrollmentID, [Month], [Year]),
        CONSTRAINT UQ_FeePayment_Receipt UNIQUE (ReceiptNumber)
    );
END;

IF OBJECT_ID('dbo.SalaryTable', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.SalaryTable', 'PaidByAdminID') IS NULL
    DROP TABLE dbo.SalaryTable;

IF OBJECT_ID('dbo.SalaryTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SalaryTable (
        SalaryID        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Salary PRIMARY KEY,
        TeacherID       INT NOT NULL CONSTRAINT FK_Salary_Teacher REFERENCES dbo.TeacherTable(TeacherID),
        [Month]         NVARCHAR(20) NOT NULL,
        [Year]          NVARCHAR(10) NOT NULL,
        Amount          DECIMAL(10,2) NOT NULL,
        PaymentDate     DATE NOT NULL,
        SlipNumber      NVARCHAR(30) NOT NULL,
        PaidByAdminID   INT NOT NULL CONSTRAINT FK_Salary_Admin REFERENCES dbo.UserTable(UserID),
        CONSTRAINT UQ_Salary UNIQUE (TeacherID, [Month], [Year]),
        CONSTRAINT UQ_Salary_Slip UNIQUE (SlipNumber)
    );
END;

IF OBJECT_ID('dbo.ExpenseTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExpenseTable (
        ExpenseID           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Expense PRIMARY KEY,
        Category            NVARCHAR(100) NOT NULL,
        Description         NVARCHAR(300) NULL,
        Amount              DECIMAL(10,2) NOT NULL,
        ExpenseDate         DATE NOT NULL,
        AcademicYearID      INT NOT NULL CONSTRAINT FK_Expense_Year REFERENCES dbo.AcademicYearTable(YearID),
        RecordedByAdminID   INT NOT NULL CONSTRAINT FK_Expense_Admin REFERENCES dbo.UserTable(UserID)
    );
END;

IF OBJECT_ID('dbo.PromotionTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PromotionTable (
        PromotionID         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Promotion PRIMARY KEY,
        EnrollmentID        INT NOT NULL CONSTRAINT FK_Promotion_Enrollment REFERENCES dbo.EnrollmentTable(EnrollmentID),
        FromClassID         INT NOT NULL CONSTRAINT FK_Promotion_FromClass REFERENCES dbo.ClassTable(ClassID),
        ToClassID           INT NOT NULL CONSTRAINT FK_Promotion_ToClass REFERENCES dbo.ClassTable(ClassID),
        AcademicYearID      INT NOT NULL CONSTRAINT FK_Promotion_Year REFERENCES dbo.AcademicYearTable(YearID),
        PromotedOn          DATETIME NOT NULL CONSTRAINT DF_Promotion_PromotedOn DEFAULT GETDATE(),
        PromotedByAdminID   INT NOT NULL CONSTRAINT FK_Promotion_Admin REFERENCES dbo.UserTable(UserID)
    );
END;
GO

PRINT '=== Verification ===';
SELECT 'EnrollmentTable' AS [Table], COUNT(*) AS [Rows] FROM dbo.EnrollmentTable;
SELECT 'ActiveYearID' AS [Check], YearID FROM dbo.AcademicYearTable WHERE IsActive = 1;

IF COL_LENGTH('dbo.StudentTable', 'ClassID') IS NOT NULL
BEGIN
    DECLARE @StudentsWithClass INT = (SELECT COUNT(*) FROM dbo.StudentTable WHERE ClassID IS NOT NULL);
    DECLARE @Enrollments INT = (SELECT COUNT(*) FROM dbo.EnrollmentTable);
    PRINT 'Students with ClassID: ' + CAST(@StudentsWithClass AS VARCHAR(20));
    PRINT 'Enrollment rows: ' + CAST(@Enrollments AS VARCHAR(20));
END

PRINT '=== Phase 1 complete (1.1–1.6). Run Phase1_Step1_7_DropClassID.sql after WPF update. ===';
