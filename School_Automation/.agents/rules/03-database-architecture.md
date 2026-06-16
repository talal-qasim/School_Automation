---
trigger: always_on
description: Canonical database schema, relationships, UI-to-table mapping, and target enrollment model for School Automation.
---

# Rule 03 — Database Architecture (Canonical)

> **Authority:** This file is the single source of truth for database schema, relationships, and UI↔table mapping.  
> If `memory-bank/architecture.md`, old `database_schema.md`, or inline comments disagree with this file, **this file wins**.

---

## System context

| Item | Value |
|------|--------|
| **Database** | `School_Automation` on Microsoft SQL Server |
| **Access** | WPF code-behind → `Microsoft.Data.SqlClient` → parameterized SQL (no EF, no API in Phase 1) |
| **Connection string** | Per-window today: `Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;` |
| **Files on disk** | `StudentPhotos/`, `TeacherCVs/` under app base directory; paths stored in `PhotoPath` / `CVPath` |

### Design principle

- **`StudentTable` / `TeacherTable`** = permanent identity (who the person is).
- **`EnrollmentTable` + `AcademicYearTable`** = year-specific academics (class, roll, fees, attendance, results).
- **Never** attach year-scoped data only to `StudentTable` after migration.

### Data flow

```mermaid
flowchart LR
    LP[LandingPage] --> MW[MainWindow]
    LP --> TR[TeacherRegistration]
    LP --> AL[AdminLogin]
    AL --> AD[AdminDashboard]
    AD --> AY[AcademicYear]
    AD --> TA[TeacherAssignment]
    AD --> ES[ExamSchedule]

    MW & TR & AL & AD & AY & TA & ES --> SQL[SqlConnection]
    SQL --> DB[(School_Automation)]
```

---

## Current schema (implemented in code today)

### Tables in active use

| Table | Screens | Purpose |
|-------|---------|---------|
| `UserTable` | `AdminLogin`, `AdminDashboard` | Logins; `ReferenceID` → Student or Teacher |
| `StudentTable` | `MainWindow`, `AdminDashboard` | Identity + **`ClassID`** (legacy) + `Status` |
| `TeacherTable` | `TeacherRegistration`, `AdminDashboard` | Identity + `Status` |
| `ClassTable` | Many | Master classes |
| `SubjectTable` | `ExamSchedule`, `TeacherAssignment` | Subjects per class |
| `ExamScheduleTable` | `ExamSchedule` | Exam rows with active `AcademicYearID` |
| `AcademicYearTable` | `AcademicYear`, `TeacherAssignment` | Years; one `IsActive = 1` |
| `TeacherAssignmentTable` | `TeacherAssignment` | Teacher + class + subject + **`YearID`** |
| `EnrollmentTable` | `MainWindow`, `AdminDashboard`, operations | Active-year student placement, fees, roll, section, status |
| `AttendanceTable`, `ResultTable`, `FeePaymentTable`, `SalaryTable`, `ExpenseTable`, `PromotionTable` | Operations | Enrollment-based school operations |

**Not in codebase yet:** quiz/lead tables.

### `dbo.UserTable`

| Column | Type | Notes |
|--------|------|--------|
| `UserID` | INT PK IDENTITY | |
| `Username` | NVARCHAR | Unique; pattern `{name}@qasschoolsystem` |
| `PasswordHash` | NVARCHAR | **Target:** BCrypt. **Today:** often plaintext on approve |
| `Role` | NVARCHAR | `Admin`, `Student`, `Teacher` |
| `ReferenceID` | INT | `StudentID` or `TeacherID` for Student/Teacher roles |
| `Email` | NVARCHAR(100) | **Target column** — add in migration; not in all INSERTs yet |

### `dbo.StudentTable`

| Column | Type | Notes |
|--------|------|--------|
| `StudentID` | INT PK IDENTITY | |
| `FullName`, `FatherName`, `FatherOccupation` | NVARCHAR | |
| `DateOfBirth` | DATE | |
| `Gender`, `PhoneNumber`, `BForm` | NVARCHAR | |
| `Email` | NVARCHAR | Credential email on approve |
| `ClassID` | INT FK → `ClassTable` | **Remove after Enrollment migration** |
| `PhotoPath` | NVARCHAR | Prefer relative path under `StudentPhotos\` |
| `Address` | NVARCHAR | |
| `Status` | NVARCHAR | `Pending`, `Approved`, `Rejected` |
| `RegisteredOn` | DATETIME | DB default `GETDATE()` recommended |
| `StudentType` | NVARCHAR(20) | **Target:** default `Physical` |

### `dbo.TeacherTable`

| Column | Type | Notes |
|--------|------|--------|
| `TeacherID` | INT PK IDENTITY | |
| `FullName`, `FatherName`, `DateOfBirth`, `Gender` | | |
| `CNIC`, `PhoneNumber`, `Email` | NVARCHAR | |
| `Qualification`, `PreviousSchool`, `Address` | NVARCHAR | |
| `CVPath` | NVARCHAR | PDF under `TeacherCVs\` |
| `Status` | NVARCHAR | `Pending`, `Approved`, `Rejected` |
| `RegisteredOn` | DATETIME | |

### `dbo.ClassTable`

| Column | Type | Notes |
|--------|------|--------|
| `ClassID` | INT PK IDENTITY | |
| `ClassName` | NVARCHAR UNIQUE | Play Group … Class 8 |
| `SortOrder` | INT | **Target** — promotion ordering |
| `NextClassID` | INT FK self | **Target** — next class in chain |

### `dbo.SubjectTable`

| Column | Type | Notes |
|--------|------|--------|
| `SubjectID` | INT PK IDENTITY | |
| `SubjectName` | NVARCHAR | |
| `ClassID` | INT FK → `ClassTable` | |

### `dbo.ExamScheduleTable`

| Column | Type | Notes |
|--------|------|--------|
| `ScheduleID` | INT PK IDENTITY | |
| `SpellName` | NVARCHAR | |
| `ClassID` | INT FK | |
| `ExamDate` | DATE | |
| `DayName` | NVARCHAR | |
| `SubjectID` | INT FK nullable | NULL when `IsOff = 1` |
| `IsOff` | BIT | |
| `ResultDeclareDate` | DATE | |
| `AcademicYearID` | INT FK → `AcademicYearTable.YearID` | **Target** — required on INSERT |

### `dbo.AcademicYearTable`

| Column | Type | Notes |
|--------|------|--------|
| `YearID` | INT PK IDENTITY | Code uses **`YearID`**, not `AcademicYearID` |
| `YearName` | NVARCHAR | e.g. `2025-2026` |
| `StartDate`, `EndDate` | DATE | |
| `IsActive` | BIT | One active year for new records |

### `dbo.TeacherAssignmentTable`

| Column | Type | Notes |
|--------|------|--------|
| `AssignmentID` | INT PK IDENTITY | |
| `TeacherID` | INT FK → `TeacherTable` | |
| `ClassID` | INT FK → `ClassTable` | |
| `SubjectID` | INT FK → `SubjectTable` | |
| `YearID` | INT FK → `AcademicYearTable.YearID` | **Live column name is `YearID`** |

Unique in app: `(TeacherID, ClassID, SubjectID, YearID)`.

### Current ER

```mermaid
erDiagram
    AcademicYearTable ||--o{ TeacherAssignmentTable : YearID
    ClassTable ||--o{ StudentTable : ClassID
    ClassTable ||--o{ SubjectTable : ClassID
    ClassTable ||--o{ ExamScheduleTable : ClassID
    ClassTable ||--o{ TeacherAssignmentTable : ClassID
    SubjectTable ||--o{ ExamScheduleTable : SubjectID
    SubjectTable ||--o{ TeacherAssignmentTable : SubjectID
    TeacherTable ||--o{ TeacherAssignmentTable : TeacherID
    StudentTable ||--o| UserTable : ReferenceID
    TeacherTable ||--o| UserTable : ReferenceID
```

### UI → database (current)

| Window | Operations | Tables |
|--------|------------|--------|
| `MainWindow` | INSERT student identity + active-year enrollment, `Status='Pending'` | `StudentTable`, `EnrollmentTable`, `ClassTable` |
| `TeacherRegistration` | INSERT teacher `Pending` | `TeacherTable` |
| `AdminLogin` | Plaintext password compare | `UserTable` |
| `AdminDashboard` | JOIN via active-year enrollment; approve/reject; INSERT BCrypt `UserTable` accounts | `StudentTable`, `EnrollmentTable`, `TeacherTable`, `ClassTable`, `UserTable` |
| `AcademicYear` | CRUD years, set active | `AcademicYearTable` |
| `TeacherAssignment` | INSERT/DELETE for active `YearID` | `TeacherAssignmentTable` + joins |
| `ExamSchedule` | Bulk INSERT schedule with active `AcademicYearID` | `ExamScheduleTable`, `ClassTable`, `SubjectTable`, `AcademicYearTable` |
| `ExamSchedulePdfGenerator` | No DB — in-memory from parent | — |

### Status model (do not mix)

| Table | Values | Meaning |
|-------|--------|---------|
| `StudentTable.Status` | `Pending`, `Approved`, `Rejected` | Admission / account lifecycle |
| `EnrollmentTable.Status` (target) | `Pending`, `Active`, `Rejected`, `Transferred` | Per-year placement |

On approve: `StudentTable` → `Approved`; `EnrollmentTable` → `Active`.

---

## Target schema (after Phase 1–2 migration)

### Hub: `EnrollmentTable`

```text
StudentTable + AcademicYearTable + ClassTable → EnrollmentTable
  → AttendanceTable, ResultTable, FeePaymentTable, PromotionTable
```

### New tables (Phase 1 DDL)

| Table | Key FKs | Unique |
|-------|---------|--------|
| `EnrollmentTable` | Student, Class, AcademicYear | `(StudentID, AcademicYearID)` |
| `AttendanceTable` | Enrollment, Teacher | `(EnrollmentID, Date)` |
| `ResultTable` | Enrollment, Subject, Teacher | `(EnrollmentID, SubjectID, SpellName)` |
| `FeePaymentTable` | Enrollment, Admin | `(EnrollmentID, Month, Year)` |
| `SalaryTable` | Teacher, Admin | `(TeacherID, Month, Year)` |
| `ExpenseTable` | AcademicYear, Admin | — |
| `PromotionTable` | Enrollment, classes, year | — |

### `EnrollmentTable` (target definition)

| Column | Type | Notes |
|--------|------|--------|
| `EnrollmentID` | INT PK IDENTITY | |
| `StudentID` | INT FK | |
| `ClassID` | INT FK | |
| `AcademicYearID` | INT FK → `AcademicYearTable.YearID` | |
| `RollNumber` | NVARCHAR(20) | |
| `AdmissionFee`, `MonthlyFee` | DECIMAL(10,2) | |
| `Section` | NVARCHAR(5) | |
| `Status` | NVARCHAR(20) | Default `Pending` |
| `EnrolledOn` | DATETIME | Default `GETDATE()` |

Backfill mapping: `Approved` → `Active`; `Pending` → `Pending`; else `Rejected`.

### Target ER

```mermaid
erDiagram
    AcademicYearTable ||--o{ EnrollmentTable : AcademicYearID
    AcademicYearTable ||--o{ TeacherAssignmentTable : YearID
    AcademicYearTable ||--o{ ExamScheduleTable : AcademicYearID
    AcademicYearTable ||--o{ ExpenseTable : AcademicYearID

    StudentTable ||--o{ EnrollmentTable : StudentID
    ClassTable ||--o{ EnrollmentTable : ClassID

    EnrollmentTable ||--o{ AttendanceTable : EnrollmentID
    EnrollmentTable ||--o{ ResultTable : EnrollmentID
    EnrollmentTable ||--o{ FeePaymentTable : EnrollmentID
    EnrollmentTable ||--o{ PromotionTable : EnrollmentID

    TeacherTable ||--o{ TeacherAssignmentTable : TeacherID
    TeacherTable ||--o{ AttendanceTable : MarkedByTeacherID
    TeacherTable ||--o{ ResultTable : EnteredByTeacherID
    TeacherTable ||--o{ SalaryTable : TeacherID

    UserTable ||--o{ FeePaymentTable : CollectedByAdminID
    UserTable ||--o| StudentTable : ReferenceID
    UserTable ||--o| TeacherTable : ReferenceID
```

### Query rules after migration

1. **Student class for active year:** `StudentTable` → `EnrollmentTable` → `ClassTable` WHERE `AcademicYearID = active year`.
2. **Attendance / results / fees:** always use `EnrollmentID`, not `StudentID` alone.
3. **Teacher scope:** filter via `TeacherAssignmentTable` for active `YearID`.
4. **All SQL:** parameterized only — never string-concatenate user input.

### Deferred (not Phase 1)

- ASP.NET Core API / EF Core → Phase 2 (React portal).
- Cloud file storage → relative paths now; URLs later without schema change.
- `LeadTable`, `QuizTable`, `QuizQuestionTable`, `QuizAttemptTable` → Phase 3 product.

### Already exists — do not recreate

| Item | Evidence |
|------|----------|
| `AcademicYearTable` | `AcademicYear.xaml.cs` |
| `TeacherAssignmentTable` | `TeacherAssignment.xaml.cs` |
| `StudentTable.Email`, `PhotoPath` | `MainWindow.xaml.cs` |
| `TeacherTable.CVPath` | `TeacherForm.xaml.cs` |
| `UserTable.ReferenceID` | `AdminDashboard.xaml.cs` |

---

## Phase 2 delta (sections, registration numbers, fee ledger, assessments) — APPLIED

Script: `scripts/Phase2_Delta_Sections_Reg_Ledger.sql` (idempotent). Adds:

| Object | Notes |
|--------|-------|
| `SectionTable` | `SectionID` PK, `ClassID` FK, `SectionName`, `InchargeTeacherID` FK (one section per teacher), `IsActive` |
| `ClassTable.ClassCode` | wing+class code, e.g. `PRI01`; used in registration numbers |
| `StudentTable.RegistrationNumber` | permanent login username, `QAS-{ClassCode}-{AdmYear}-{Seq4}` |
| `EnrollmentTable.SectionID` / `LeftOn` / `LeftReason` | section placement + struck-off bookkeeping |
| `TeacherAssignmentTable.SectionID` | subject taught to a section; unique now `(TeacherID,ClassID,SubjectID,SectionID,YearID)` |
| `FeeLedgerTable` | monthly charge: `BaseFee`,`ConcessionAmount`,`Fine`,`NetPayable`(persisted),`AmountPaid`,`Status`; unique `(EnrollmentID,FeeType,MonthName,YearLabel)` |
| `FeePaymentTable.LedgerID` | links payment→ledger; one-payment-per-month unique **removed** (partial payments) |
| `ResultTable.AssessmentType`/`MonthName`/`ReturnReason` | Monthly Test vs Spell; unique now includes AssessmentType+MonthName |
| `ResultRemarks.AssessmentType`/`MonthName` | per assessment |
| `LessonPlanTable.SectionID`/`ReturnReason`, `NoticeBoardTable.SectionID` | section scoping |
| `FeeSettingsTable.SetByAdminID` | audit |
| ~~`FeeRecordTable`~~ | dropped (was empty/broken) |

### Conventions established with this delta
- **Identity vs year:** `StudentTable.RegistrationNumber` (permanent, login) vs `EnrollmentTable.RollNumber` (per section, per year).
- **Current students** = students with an `Active` enrollment in the active year (struck-off → `EnrollmentTable.Status='StruckOff'` + `LeftOn`/`LeftReason`, excluded from current views, retained in history).
- **Incharge** lives on `SectionTable.InchargeTeacherID` (section-level). Legacy `TeacherTable.InchargeClassID` is deprecated.
- **Promotion** = next-year: bulk-create new enrollments for the next year/section; record in `PromotionHistoryTable`.
- **Fees:** `FeeLedgerTable` is the charge ledger; `FeePaymentTable` records each (possibly partial) payment against a ledger row.

---

## Maintenance

When schema or queries change:

1. Update **this file** first.
2. Update [04-implementation-plan.md](./04-implementation-plan.md) if phase/status changes.
3. Update [feature-map.md](../../memory-bank/feature-map.md) for new screens only.
4. Run `dotnet build` after WPF query changes.
