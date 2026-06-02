/*
  Replaces legacy Attendance/Result/Salary tables with enrollment-based schema.
  Safe when tables are empty or legacy test data only.
*/
SET NOCOUNT ON;

IF OBJECT_ID('dbo.AttendanceTable', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.AttendanceTable', 'EnrollmentID') IS NULL
BEGIN
    PRINT 'Recreating AttendanceTable...';
    DROP TABLE dbo.AttendanceTable;
END;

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
BEGIN
    PRINT 'Recreating ResultTable...';
    DROP TABLE dbo.ResultTable;
END;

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

IF OBJECT_ID('dbo.SalaryTable', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.SalaryTable', 'PaidByAdminID') IS NULL
BEGIN
    PRINT 'Recreating SalaryTable...';
    DROP TABLE dbo.SalaryTable;
END;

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

PRINT 'Operational tables aligned with Phase 3 schema.';
