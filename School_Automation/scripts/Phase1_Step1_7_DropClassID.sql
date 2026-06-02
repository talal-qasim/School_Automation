/*
  Phase 1.7 — Drop legacy StudentTable.ClassID
*/
SET NOCOUNT ON;

IF COL_LENGTH('dbo.StudentTable', 'ClassID') IS NOT NULL
BEGIN
    DECLARE @fk SYSNAME;
    SELECT @fk = fk.name
    FROM sys.foreign_keys fk
    INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
    INNER JOIN sys.columns c ON fkc.parent_column_id = c.column_id AND fkc.parent_object_id = c.object_id
    WHERE fk.parent_object_id = OBJECT_ID('dbo.StudentTable') AND c.name = 'ClassID';

    IF @fk IS NOT NULL
    BEGIN
        DECLARE @sql NVARCHAR(500) = N'ALTER TABLE dbo.StudentTable DROP CONSTRAINT ' + QUOTENAME(@fk);
        EXEC sp_executesql @sql;
        PRINT 'Dropped FK: ' + @fk;
    END

    ALTER TABLE dbo.StudentTable DROP COLUMN ClassID;
    PRINT 'Dropped StudentTable.ClassID.';
END
ELSE
    PRINT 'StudentTable.ClassID already removed.';
