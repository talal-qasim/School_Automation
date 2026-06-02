/* Set NextClassID chain by SortOrder / ClassID order. Run once after Phase 1. */
SET NOCOUNT ON;

;WITH Ordered AS (
    SELECT ClassID, ClassName,
           ROW_NUMBER() OVER (ORDER BY ISNULL(SortOrder, ClassID), ClassID) AS rn
    FROM dbo.ClassTable
)
UPDATE c
SET NextClassID = nxt.ClassID
FROM dbo.ClassTable c
INNER JOIN Ordered o ON c.ClassID = o.ClassID
LEFT JOIN Ordered nxt ON nxt.rn = o.rn + 1;

UPDATE dbo.ClassTable SET NextClassID = NULL
WHERE ClassID = (SELECT TOP 1 ClassID FROM dbo.ClassTable ORDER BY ISNULL(SortOrder, ClassID) DESC, ClassID DESC);

PRINT 'Class promotion chain updated.';
