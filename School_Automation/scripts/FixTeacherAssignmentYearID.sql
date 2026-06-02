/*
  Fix TeacherAssignmentTable.YearID for databases that had the table before
  the academic-year migration. Safe to run repeatedly.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID('dbo.TeacherAssignmentTable', 'U') IS NULL
BEGIN
    RAISERROR('TeacherAssignmentTable does not exist.', 16, 1);
    RETURN;
END;

DECLARE @ActiveYearID INT = (
    SELECT TOP 1 YearID
    FROM dbo.AcademicYearTable
    WHERE IsActive = 1
    ORDER BY YearID
);

IF @ActiveYearID IS NULL
BEGIN
    RAISERROR('No active academic year found. Create or activate an academic year first.', 16, 1);
    RETURN;
END;

IF COL_LENGTH('dbo.TeacherAssignmentTable', 'YearID') IS NULL
BEGIN
    ALTER TABLE dbo.TeacherAssignmentTable ADD YearID INT NULL;
    PRINT 'Added TeacherAssignmentTable.YearID.';
END;

EXEC sp_executesql
    N'UPDATE dbo.TeacherAssignmentTable
      SET YearID = @ActiveYearID
      WHERE YearID IS NULL;',
    N'@ActiveYearID INT',
    @ActiveYearID;

DECLARE @NullYearRows INT = 0;
EXEC sp_executesql
    N'SELECT @NullYearRows = COUNT(*)
      FROM dbo.TeacherAssignmentTable
      WHERE YearID IS NULL;',
    N'@NullYearRows INT OUTPUT',
    @NullYearRows OUTPUT;

IF @NullYearRows > 0
BEGIN
    RAISERROR('TeacherAssignmentTable.YearID still contains NULL values.', 16, 1);
    RETURN;
END;

IF EXISTS (
    SELECT 1
    FROM sys.columns c
    WHERE c.object_id = OBJECT_ID('dbo.TeacherAssignmentTable')
      AND c.name = 'YearID'
      AND c.is_nullable = 1
)
BEGIN
    EXEC sp_executesql N'ALTER TABLE dbo.TeacherAssignmentTable ALTER COLUMN YearID INT NOT NULL;';
    PRINT 'Made TeacherAssignmentTable.YearID NOT NULL.';
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_TeacherAssignment_Year'
      AND parent_object_id = OBJECT_ID('dbo.TeacherAssignmentTable')
)
BEGIN
    ALTER TABLE dbo.TeacherAssignmentTable
    ADD CONSTRAINT FK_TeacherAssignment_Year
        FOREIGN KEY (YearID) REFERENCES dbo.AcademicYearTable(YearID);
    PRINT 'Added FK_TeacherAssignment_Year.';
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.key_constraints
    WHERE name = 'UQ_TeacherAssignment_TeacherClassSubjectYear'
      AND parent_object_id = OBJECT_ID('dbo.TeacherAssignmentTable')
)
BEGIN
    DECLARE @DuplicateAssignmentGroups INT = 0;
    EXEC sp_executesql
        N'SELECT @DuplicateAssignmentGroups = COUNT(*)
          FROM (
              SELECT TeacherID, ClassID, SubjectID, YearID
              FROM dbo.TeacherAssignmentTable
              GROUP BY TeacherID, ClassID, SubjectID, YearID
              HAVING COUNT(*) > 1
          ) d;',
        N'@DuplicateAssignmentGroups INT OUTPUT',
        @DuplicateAssignmentGroups OUTPUT;

    IF @DuplicateAssignmentGroups = 0
    BEGIN
        ALTER TABLE dbo.TeacherAssignmentTable
        ADD CONSTRAINT UQ_TeacherAssignment_TeacherClassSubjectYear
            UNIQUE (TeacherID, ClassID, SubjectID, YearID);
        PRINT 'Added UQ_TeacherAssignment_TeacherClassSubjectYear.';
    END
    ELSE
    BEGIN
        PRINT 'Skipped unique constraint because duplicate assignments exist.';
    END;
END;

PRINT 'TeacherAssignmentTable.YearID is ready.';
