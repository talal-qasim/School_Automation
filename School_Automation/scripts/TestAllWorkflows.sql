/*
  End-to-end database smoke test for the WPF button workflows.
  Runs inside a transaction and rolls back all test entries.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF COL_LENGTH('dbo.TeacherAssignmentTable', 'YearID') IS NULL
BEGIN
    RAISERROR('TeacherAssignmentTable.YearID is missing. Run FixTeacherAssignmentYearID.sql first.', 16, 1);
    RETURN;
END;

DECLARE @YearID INT = (
    SELECT TOP 1 YearID
    FROM dbo.AcademicYearTable
    WHERE IsActive = 1
    ORDER BY YearID
);
DECLARE @AdminID INT = (SELECT TOP 1 UserID FROM dbo.UserTable WHERE Role = 'Admin' ORDER BY UserID);
DECLARE @TeacherID INT = (SELECT TOP 1 TeacherID FROM dbo.TeacherTable WHERE Status = 'Approved' ORDER BY TeacherID);
DECLARE @ClassID INT;
DECLARE @ToClassID INT;
DECLARE @SubjectID INT;

SELECT TOP 1
    @ClassID = c.ClassID,
    @ToClassID = c.NextClassID,
    @SubjectID = s.SubjectID
FROM dbo.ClassTable c
INNER JOIN dbo.SubjectTable s ON c.ClassID = s.ClassID
WHERE c.NextClassID IS NOT NULL
ORDER BY ISNULL(c.SortOrder, c.ClassID), c.ClassID, s.SubjectID;

IF @YearID IS NULL OR @AdminID IS NULL OR @TeacherID IS NULL OR @ClassID IS NULL OR @SubjectID IS NULL OR @ToClassID IS NULL
BEGIN
    RAISERROR('Missing prerequisite data: active year, admin, approved teacher, class promotion chain, or subject.', 16, 1);
    RETURN;
END;

BEGIN TRY
    BEGIN TRAN;

    INSERT INTO dbo.StudentTable
        (FullName, FatherName, FatherOccupation, DateOfBirth, Gender,
         PhoneNumber, BForm, Email, PhotoPath, Address, Status)
    VALUES
        (N'Workflow Smoke Student', N'Smoke Father', N'Tester', '2015-01-01', N'Male',
         N'03001234567', N'12345-1234567-1', N'workflow-smoke@example.com',
         N'StudentPhotos\workflow-smoke.jpg', N'Workflow test address', N'Pending');

    DECLARE @StudentID INT = SCOPE_IDENTITY();

    INSERT INTO dbo.EnrollmentTable (StudentID, ClassID, AcademicYearID, Status)
    VALUES (@StudentID, @ClassID, @YearID, N'Pending');

    DECLARE @EnrollmentID INT = SCOPE_IDENTITY();

    UPDATE dbo.StudentTable
    SET Status = 'Approved'
    WHERE StudentID = @StudentID;

    UPDATE dbo.EnrollmentTable
    SET Status = 'Active'
    WHERE EnrollmentID = @EnrollmentID;

    INSERT INTO dbo.UserTable (Username, PasswordHash, Role, ReferenceID, Email)
    VALUES
        (N'workflow-smoke-' + CONVERT(NVARCHAR(36), NEWID()),
         N'$2a$11$workflowSmokeRollbackHashValueOnly',
         N'Student', @StudentID, N'workflow-smoke@example.com');

    DELETE FROM dbo.TeacherAssignmentTable
    WHERE TeacherID = @TeacherID
      AND ClassID = @ClassID
      AND SubjectID = @SubjectID
      AND YearID = @YearID;

    INSERT INTO dbo.TeacherAssignmentTable (TeacherID, ClassID, SubjectID, YearID)
    VALUES (@TeacherID, @ClassID, @SubjectID, @YearID);

    INSERT INTO dbo.ExamScheduleTable
        (SpellName, ClassID, ExamDate, DayName, SubjectID, IsOff, ResultDeclareDate, AcademicYearID)
    VALUES
        (N'Workflow Smoke Spell', @ClassID, CAST(GETDATE() AS DATE),
         DATENAME(WEEKDAY, GETDATE()), @SubjectID, 0, DATEADD(DAY, 7, CAST(GETDATE() AS DATE)), @YearID);

    MERGE dbo.AttendanceTable AS t
    USING (SELECT @EnrollmentID AS EnrollmentID, CAST(GETDATE() AS DATE) AS [Date]) AS s
    ON t.EnrollmentID = s.EnrollmentID AND t.[Date] = s.[Date]
    WHEN MATCHED THEN
        UPDATE SET Status = N'Present', MarkedByTeacherID = @TeacherID, MarkedOn = GETDATE()
    WHEN NOT MATCHED THEN
        INSERT (EnrollmentID, [Date], Status, MarkedByTeacherID)
        VALUES (@EnrollmentID, s.[Date], N'Present', @TeacherID);

    MERGE dbo.ResultTable AS t
    USING (SELECT @EnrollmentID AS EnrollmentID, @SubjectID AS SubjectID, N'Workflow Smoke Spell' AS SpellName) AS s
    ON t.EnrollmentID = s.EnrollmentID AND t.SubjectID = s.SubjectID AND t.SpellName = s.SpellName
    WHEN MATCHED THEN
        UPDATE SET MarksObtained = 85, TotalMarks = 100, Grade = N'B',
            EnteredByTeacherID = @TeacherID, Status = N'Pending', ApprovedByAdminID = NULL
    WHEN NOT MATCHED THEN
        INSERT (EnrollmentID, SubjectID, SpellName, MarksObtained, TotalMarks, Grade, EnteredByTeacherID, Status)
        VALUES (@EnrollmentID, @SubjectID, N'Workflow Smoke Spell', 85, 100, N'B', @TeacherID, N'Pending');

    UPDATE dbo.ResultTable
    SET Status = N'Approved', ApprovedByAdminID = @AdminID
    WHERE EnrollmentID = @EnrollmentID AND SubjectID = @SubjectID AND SpellName = N'Workflow Smoke Spell';

    INSERT INTO dbo.FeePaymentTable
        (EnrollmentID, [Month], [Year], AmountPaid, PaymentDate, ReceiptNumber, CollectedByAdminID)
    VALUES
        (@EnrollmentID, N'June', N'2026', 1000, CAST(GETDATE() AS DATE),
         N'TESTFEE-' + LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N''), 20), @AdminID);

    INSERT INTO dbo.SalaryTable
        (TeacherID, [Month], [Year], Amount, PaymentDate, SlipNumber, PaidByAdminID)
    VALUES
        (@TeacherID, N'June', N'2026', 50000, CAST(GETDATE() AS DATE),
         N'TESTSLR-' + LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N''), 20), @AdminID);

    INSERT INTO dbo.ExpenseTable
        (Category, Description, Amount, ExpenseDate, AcademicYearID, RecordedByAdminID)
    VALUES
        (N'Test', N'Workflow smoke rollback', 100, CAST(GETDATE() AS DATE), @YearID, @AdminID);

    INSERT INTO dbo.PromotionTable
        (EnrollmentID, FromClassID, ToClassID, AcademicYearID, PromotedByAdminID)
    VALUES
        (@EnrollmentID, @ClassID, @ToClassID, @YearID, @AdminID);

    UPDATE dbo.EnrollmentTable
    SET ClassID = @ToClassID, Status = N'Active'
    WHERE EnrollmentID = @EnrollmentID AND AcademicYearID = @YearID;

    ROLLBACK TRAN;
    PRINT 'All workflow smoke tests passed (rolled back).';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    THROW;
END CATCH;
