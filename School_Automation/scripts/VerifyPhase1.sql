SET NOCOUNT ON;
PRINT '--- Schema checks ---';
SELECT t.name AS TableName FROM sys.tables t WHERE t.schema_id = SCHEMA_ID('dbo')
  AND t.name IN ('EnrollmentTable','AttendanceTable','ResultTable','FeePaymentTable','SalaryTable','ExpenseTable','PromotionTable','TeacherAssignmentTable')
ORDER BY t.name;

SELECT COL_LENGTH('dbo.StudentTable','ClassID') AS ClassID_Gone,
       COL_LENGTH('dbo.StudentTable','StudentType') AS StudentType,
       COL_LENGTH('dbo.ExamScheduleTable','AcademicYearID') AS ExamYear,
       COL_LENGTH('dbo.UserTable','Email') AS UserEmail,
       COL_LENGTH('dbo.TeacherAssignmentTable','YearID') AS TeacherAssignmentYear;

PRINT '--- Data ---';
SELECT * FROM dbo.AcademicYearTable;
SELECT e.EnrollmentID, s.FullName, c.ClassName, e.Status, a.YearName
FROM dbo.EnrollmentTable e
JOIN dbo.StudentTable s ON e.StudentID = s.StudentID
JOIN dbo.ClassTable c ON e.ClassID = c.ClassID
JOIN dbo.AcademicYearTable a ON e.AcademicYearID = a.YearID;
