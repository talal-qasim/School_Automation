# Application Feature Map

Screen registry and status. **Schema, columns, and migration order:** see [.agents/rules/03-database-architecture.md](../.agents/rules/03-database-architecture.md) and [.agents/rules/04-implementation-plan.md](../.agents/rules/04-implementation-plan.md).

**Phase 2 status: COMPLETE** (desktop + API + Blazor hosts). See `IMPLEMENTATION_PLAN.md` progress log.

---

## Features

### 1. Unified Navigation Portal
- **Files:** `LandingPage.xaml`, `LandingPage.xaml.cs`
- **Description:** Hub for Student registration, Teacher enrollment, Admin login.
- **Database:** None
- **Status:** `Complete`

### 2. Student Admission Registration
- **Files:** `StudentRegistrationPage.xaml`, `StudentRegistrationPage.xaml.cs`
- **Description:** Student biographical form, class selection, photo upload, pending approval. Section/roll/registration-number assigned at approval.
- **Database:** `ClassTable`, `StudentTable`, `EnrollmentTable`
- **Status:** `Complete`

### 3. Teacher Enrollment Registration
- **Files:** `TeacherRegistrationPage.xaml`, `TeacherRegistrationPage.xaml.cs`
- **Description:** Teacher application with CV upload, pending approval.
- **Database:** `TeacherTable`
- **Status:** `Complete`

### 4. Administrative Security Portal
- **Files:** `AdminLogin.xaml`, `AdminLogin.xaml.cs`
- **Status:** `Complete`

### 5. Admin Control Dashboard
- **Files:** `AdminDashboard.xaml`, `AdminDashboard.xaml.cs`
- **Description:** Metrics, approve/reject, fee management, results review, salary, revenue (net of expenses).
- **Phase 2:** registration numbers, section incharge, fee PDFs, assessment filters, salary increments.
- **Status:** `Complete`

### 6. Academic Year Management
- **Files:** `AcademicYear.xaml`, `AcademicYear.xaml.cs`
- **Status:** `Complete`

### 7. Teacher Assignment
- **Files:** `TeacherAssignment.xaml`, `TeacherAssignment.xaml.cs`
- **Status:** `Complete`

### 8–9. Exam Timetable + PDF
- **Files:** `ExamSchedule.*`, `ExamSchedulePdfGenerator.*`
- **Status:** `Complete`

### 9b. Classes & Sections Management
- **Files:** `ClassSectionManagement.xaml`, `ClassSectionManagement.xaml.cs`
- **Status:** `Complete`

### 10. Attendance Marking
- **Files:** `TeacherDashboard.xaml(.cs)` (incharge), `AttendanceMarking.xaml(.cs)` (admin fallback)
- **Description:** Section-scoped roster via `SectionTable.InchargeTeacherID`; admin can pick class+section when no incharge.
- **Database:** `AttendanceTable`, `AttendanceEditLog`, `EnrollmentTable`, `SectionTable`
- **Status:** `Complete`

### 11. Results Entry & Approval
- **Files:** `TeacherDashboard.xaml(.cs)`, `AdminDashboard` Results panel
- **Description:** Assessment types: First Spell, Final Spell, Monthly Test (+ month). Two-step approval.
- **Database:** `ResultTable`, `ResultRemarks`
- **Status:** `Complete`

### 12. Fee Management
- **Files:** `AdminDashboard`, `FeeHelper.cs`, `FeePdfGenerator.cs`, `StudentDashboard.xaml.cs`
- **Description:** `FeeLedgerTable` + partial payments; voucher/receipt PDFs; auto late-fine; net revenue.
- **Status:** `Complete`

### 13. Teacher Salary
- **Files:** `AdminDashboard` Salary panel, `SalarySlipPdfGenerator.cs`
- **Status:** `Complete`

### 14. School Expenses
- **Files:** `ExpenseEntry.xaml`, `ExpenseEntry.xaml.cs`
- **Status:** `Complete`

### 15. Student Promotion
- **Files:** `StudentPromotion.xaml`, `StudentPromotion.xaml.cs`
- **Description:** Bulk next-year promotion; deselect held-back/struck-off; correct fee structure per path.
- **Status:** `Complete`

### 16. Notice Management (Admin)
- **Files:** `NoticeManagement.xaml`, `NoticeManagement.xaml.cs`
- **Description:** Post All / Class / Section notices.
- **Status:** `Complete`

---

## API (`School_Automation.Api`)

| Controller | Endpoints | Status |
|---|---|---|
| `AuthController` | JWT login (BCrypt) | Complete |
| `DashboardController` | student-stats, teacher-stats | Complete |
| `FeeController` | ledger, payments, defaulters | Complete |
| `ResultsController` | student results, teacher grading | Complete |
| `NoticeController` | scoped notices | Complete |
| `AttendanceController` | student-attendance, section-roster, mark | Complete |
| `LessonPlanController` | student-lessons (section-filtered), teacher-lessons | Complete |

EF models re-scaffolded from live DB (`SectionTable`, `FeeLedgerTable`, `AssessmentType`, etc.).

---

## Unified Frontend (Phase L)

| Project | Role | Status |
|---|---|---|
| `School_Automation.Shared` | Login, StudentPortal, TeacherPortal, `SchoolApiClient` | Complete |
| `School_Automation.WebApp` | Blazor Web App host (Server interactivity) | Complete |
| `School_Automation.Mobile` | MAUI Blazor Hybrid host | Complete |

**Run:** start API (`dotnet run` in `School_Automation.Api`, port 5159), then WebApp or Mobile. Login uses same credentials as WPF (`UserTable`).

---

## Optional future enhancements

- Printable credentials slip at student/teacher approval (email skipped by decision).
- Teacher salary proration by attendance (needs `TeacherAttendanceTable`).
- Full admin features in Blazor (currently WPF-only; web/mobile are student/teacher portals).
- Lesson-plan template-fill PDF (attachment→PDF system kept for now).
