SET NOCOUNT ON;
DECLARE @YearID INT = (SELECT TOP 1 YearID FROM dbo.AcademicYearTable WHERE IsActive = 1);
DECLARE @EnrollmentID INT = (SELECT TOP 1 EnrollmentID FROM dbo.EnrollmentTable WHERE Status = 'Active');
DECLARE @TeacherID INT = (SELECT TOP 1 TeacherID FROM dbo.TeacherTable WHERE Status = 'Approved');
DECLARE @SubjectID INT = (SELECT TOP 1 SubjectID FROM dbo.SubjectTable);
DECLARE @AdminID INT = (SELECT TOP 1 UserID FROM dbo.UserTable WHERE Role = 'Admin');

IF @EnrollmentID IS NULL OR @TeacherID IS NULL OR @AdminID IS NULL
BEGIN
    RAISERROR('Need active enrollment, approved teacher, and admin user.', 16, 1);
    RETURN;
END

BEGIN TRY
    BEGIN TRAN;

    MERGE dbo.AttendanceTable AS t
    USING (SELECT @EnrollmentID AS EnrollmentID, CAST(GETDATE() AS DATE) AS [Date]) AS s
    ON t.EnrollmentID = s.EnrollmentID AND t.[Date] = s.[Date]
    WHEN NOT MATCHED THEN INSERT (EnrollmentID, [Date], Status, MarkedByTeacherID)
    VALUES (@EnrollmentID, s.[Date], 'Present', @TeacherID);

    MERGE dbo.ResultTable AS t
    USING (SELECT @EnrollmentID AS EID, @SubjectID AS SID, N'Test Spell' AS Spell) AS s
    ON t.EnrollmentID = s.EID AND t.SubjectID = s.SID AND t.SpellName = s.Spell
    WHEN NOT MATCHED THEN INSERT (EnrollmentID, SubjectID, SpellName, MarksObtained, TotalMarks, Grade, EnteredByTeacherID, Status)
    VALUES (s.EID, s.SID, s.Spell, 85, 100, 'B', @TeacherID, 'Pending');

    INSERT INTO dbo.FeePaymentTable (EnrollmentID, [Month], [Year], AmountPaid, PaymentDate, ReceiptNumber, CollectedByAdminID)
    SELECT @EnrollmentID, N'June', N'2026', 1000, CAST(GETDATE() AS DATE),
           N'TEST-FEE-' + CAST(@EnrollmentID AS VARCHAR(20)), @AdminID
    WHERE NOT EXISTS (SELECT 1 FROM dbo.FeePaymentTable WHERE ReceiptNumber = N'TEST-FEE-' + CAST(@EnrollmentID AS VARCHAR(20)));

    INSERT INTO dbo.SalaryTable (TeacherID, [Month], [Year], Amount, PaymentDate, SlipNumber, PaidByAdminID)
    SELECT @TeacherID, N'June', N'2026', 50000, CAST(GETDATE() AS DATE),
           N'TEST-SLR-' + CAST(@TeacherID AS VARCHAR(20)), @AdminID
    WHERE NOT EXISTS (SELECT 1 FROM dbo.SalaryTable WHERE SlipNumber = N'TEST-SLR-' + CAST(@TeacherID AS VARCHAR(20)));

    INSERT INTO dbo.ExpenseTable (Category, Description, Amount, ExpenseDate, AcademicYearID, RecordedByAdminID)
    VALUES (N'Test', N'Phase3 smoke', 100, CAST(GETDATE() AS DATE), @YearID, @AdminID);

    ROLLBACK TRAN;
    PRINT 'Phase 3 smoke test OK (rolled back).';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    THROW;
END CATCH;
