---
trigger: always_on
description: Ordered SQL migration steps, WPF file checklist, and phase gates for School Automation schema upgrade.
---

# Rule 04 — Schema & Migration Implementation Plan (Canonical)

> **Authority:** Execution order for database migration and WPF updates.  
> Pair with [03-database-architecture.md](./03-database-architecture.md). Do not invent alternate migration sequences.

---

## Executive decisions

| Topic | Decision |
|-------|----------|
| `AcademicYearTable` | ✅ Exists — skip creation |
| `TeacherAssignmentTable` | ✅ Exists (`YearID`) — skip creation |
| `EnrollmentTable` | ❌ Missing — **top priority** |
| API layer | **Defer** until React portal (Phase 2) |
| File storage | **Relative paths** under app base now; cloud later |
| BCrypt | **Implemented** — login + approve + legacy migration on login |
| Drop `StudentTable.ClassID` | **Two-step:** migrate + WPF + verify → then DROP |
| Quiz / Lead tables | **Defer** until Phase 3 UI |

---

## Phase 0 — Freeze (no code)

1. Treat [03-database-architecture.md](./03-database-architecture.md) as canonical schema.
2. Full backup of `School_Automation` in SSMS.
3. Ensure exactly one active year: `SELECT * FROM AcademicYearTable WHERE IsActive = 1`.
4. Do not add random columns via SSMS designer without updating Rule 03.

---

## Phase 1 — SQL (SSMS, ordered)

Run as one script with verification between steps. **Do not run Step 1.7 until Phase 2 is verified.**

### 1.1 — Class promotion chain

```sql
ALTER TABLE dbo.ClassTable
ADD SortOrder INT NULL,
    NextClassID INT NULL
    CONSTRAINT FK_Class_NextClass REFERENCES dbo.ClassTable(ClassID);
-- UPDATE SortOrder and NextClassID for Play Group → Class 8
```

### 1.2 — StudentType

```sql
ALTER TABLE dbo.StudentTable
ADD StudentType NVARCHAR(20) NOT NULL
    CONSTRAINT DF_Student_StudentType DEFAULT 'Physical';
```

### 1.3 — EnrollmentTable

```sql
CREATE TABLE dbo.EnrollmentTable (
    EnrollmentID     INT IDENTITY(1,1) PRIMARY KEY,
    StudentID        INT NOT NULL REFERENCES dbo.StudentTable(StudentID),
    ClassID          INT NOT NULL REFERENCES dbo.ClassTable(ClassID),
    AcademicYearID   INT NOT NULL REFERENCES dbo.AcademicYearTable(YearID),
    RollNumber       NVARCHAR(20) NULL,
    AdmissionFee     DECIMAL(10,2) NOT NULL DEFAULT 0,
    MonthlyFee       DECIMAL(10,2) NOT NULL DEFAULT 0,
    Section          NVARCHAR(5) NULL,
    Status           NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    EnrolledOn       DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Enrollment_StudentYear UNIQUE (StudentID, AcademicYearID)
);
```

### 1.4 — Backfill

```sql
DECLARE @ActiveYearID INT = (SELECT TOP 1 YearID FROM dbo.AcademicYearTable WHERE IsActive = 1);
-- Abort if NULL

INSERT INTO dbo.EnrollmentTable (StudentID, ClassID, AcademicYearID, Status)
SELECT s.StudentID, s.ClassID, @ActiveYearID,
    CASE s.Status WHEN 'Approved' THEN 'Active' WHEN 'Pending' THEN 'Pending' ELSE 'Rejected' END
FROM dbo.StudentTable s
WHERE s.ClassID IS NOT NULL;
```

**Verify:** `COUNT(*)` in `EnrollmentTable` = students with non-null `ClassID`.

### 1.5 — ExamSchedule + UserTable

```sql
ALTER TABLE dbo.ExamScheduleTable
ADD AcademicYearID INT NULL REFERENCES dbo.AcademicYearTable(YearID);

UPDATE dbo.ExamScheduleTable
SET AcademicYearID = (SELECT TOP 1 YearID FROM dbo.AcademicYearTable WHERE IsActive = 1);

ALTER TABLE dbo.ExamScheduleTable
ALTER COLUMN AcademicYearID INT NOT NULL;

ALTER TABLE dbo.UserTable ADD Email NVARCHAR(100) NULL;
```

### 1.6 — Operational tables (DDL only; UI later)

Create in order: `AttendanceTable` → `ResultTable` → `FeePaymentTable` → `SalaryTable` → `ExpenseTable` → `PromotionTable`.

Use FKs from Rule 03 target ER. Full column lists match Antigravity/Claude migration scripts.

### 1.7 — Drop ClassID (ONLY after Phase 2 verified)

```sql
ALTER TABLE dbo.StudentTable DROP COLUMN ClassID;
```

---

## Phase 2 — WPF (required before Step 1.7)

### 2.0 — Optional shared helper

`DatabaseHelper.cs`:

- `GetActiveYearID()` — same as `TeacherAssignment.xaml.cs`
- `HashPassword` / `VerifyPassword` — BCrypt
- Single connection string source (future: config file)

### 2.1 — NuGet

```xml
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
```

### 2.2 — File change matrix

| File | Change |
|------|--------|
| `MainWindow.xaml.cs` | INSERT `StudentTable` without `ClassID`; INSERT `EnrollmentTable` with active year + `Pending`; relative `PhotoPath` |
| `AdminDashboard.xaml.cs` | All student JOINs via `EnrollmentTable` + active year; approve/reject updates both tables; BCrypt on `UserTable`; set `UserTable.Email` |
| `ExamSchedule.xaml.cs` | INSERT includes `@AcademicYearID`; block if no active year |
| `AdminLogin.xaml.cs` | SELECT hash by username; `BCrypt.Verify`; legacy plaintext → re-hash on success |
| `School_Automation.csproj` | BCrypt package |

**No changes:** `AcademicYear.xaml.cs`, `TeacherAssignment.xaml.cs`, `TeacherForm.xaml.cs`.

### 2.3 — Verification checklist

- [x] `dotnet build`
- [x] SQL Phase 1.1–1.6 (`scripts/Phase1_SchemaMigration.sql`)
- [x] SQL Phase 1.7 (`scripts/Phase1_Step1_7_DropClassID.sql`)
- [x] Smoke test (`scripts/TestEnrollmentInsert.sql`)
- [ ] Manual: Register student → `StudentTable` + `EnrollmentTable` (Pending)
- [ ] Manual: Admin dashboard class via enrollment JOIN
- [ ] Manual: Approve → `EnrollmentTable.Active`, BCrypt `UserTable`
- [ ] Manual: Exam schedule → `AcademicYearID` set
- [ ] Manual: Admin login (BCrypt + legacy fallback on first login)
- [x] Automated rollback smoke: `scripts/TestAllWorkflows.sql`

---

## Phase 3 — New UI (order)

| # | Feature | Depends on |
|---|---------|------------|
| 1 | Attendance | `EnrollmentTable`, `TeacherAssignmentTable` |
| 2 | Results | `EnrollmentTable`, assignments |
| 3 | Fees | `EnrollmentTable` |
| 4 | Salary | `TeacherTable`, `UserTable` |
| 5 | Expenses | `AcademicYearTable` |
| 6 | Promotions | `EnrollmentTable`, `ClassTable.NextClassID` |

All teacher-facing queries: active `YearID` + assignment scope. All writes: `EnrollmentID`.

---

## Phase 4 — Docs sync (after Phase 2)

1. Update Rule 03 “current” section to post-migration state.
2. Update [feature-map.md](../../memory-bank/feature-map.md) for new screens.
3. Update [decisions.md](../../memory-bank/decisions.md) for BCrypt, enrollment hub, API deferral.

---

## Phase 5 — Explicitly deferred

| Item | When |
|------|------|
| ASP.NET Core API | React student portal |
| Cloudflare R2 | Server deployment |
| Quiz / Lead tables | Phase 3 product |
| Connection string in config | Multi-machine deploy |

---

## Do not build yet

Until Phase 1 SQL (through 1.6) and Phase 2 WPF are complete:

- No new attendance/results/fee screens
- No API project
- No DROP `ClassID` (Step 1.7)

**Next action:** Run Phase 1 SQL → Phase 2 WPF → verify → Step 1.7 → Attendance UI.
