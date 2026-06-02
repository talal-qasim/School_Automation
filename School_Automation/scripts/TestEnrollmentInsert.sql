/* Smoke test: student + enrollment insert (mirrors MainWindow.xaml.cs) */
SET NOCOUNT ON;
DECLARE @YearID INT = (SELECT TOP 1 YearID FROM dbo.AcademicYearTable WHERE IsActive = 1);
DECLARE @ClassID INT = (SELECT TOP 1 ClassID FROM dbo.ClassTable ORDER BY ClassID);

BEGIN TRY
    BEGIN TRAN;

    INSERT INTO dbo.StudentTable
        (FullName, FatherName, FatherOccupation, DateOfBirth, Gender,
         PhoneNumber, BForm, Email, PhotoPath, Address, Status)
    VALUES
        (N'Test Student Phase1', N'Father Test', N'Engineer', '2015-01-01', N'Male',
         N'03001234567', N'12345-1234567-1', N'test@example.com', N'StudentPhotos\test.jpg', N'Test Addr', N'Pending');

    DECLARE @StudentID INT = SCOPE_IDENTITY();

    INSERT INTO dbo.EnrollmentTable (StudentID, ClassID, AcademicYearID, Status)
    VALUES (@StudentID, @ClassID, @YearID, N'Pending');

    ROLLBACK TRAN;
    PRINT 'Smoke test OK (rolled back). StudentID would be: ' + CAST(@StudentID AS VARCHAR(20));
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    THROW;
END CATCH;
