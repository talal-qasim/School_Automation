-- Run against School_Automation database if teacher grid fails with invalid column name.
IF COL_LENGTH('dbo.TeacherTable', 'Email') IS NULL
    ALTER TABLE dbo.TeacherTable ADD Email NVARCHAR(255) NULL;

IF COL_LENGTH('dbo.TeacherTable', 'CVPath') IS NULL
    ALTER TABLE dbo.TeacherTable ADD CVPath NVARCHAR(500) NULL;
