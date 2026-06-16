# QAS School Automation System — Implementation Plan (v3, reconciled with actual codebase)

**School:** QAS School System Muzaffargarh — Behind Telephone Exchange, Saadaat Colony, Muzaffargarh

> v3 supersedes v2. After reviewing the real repo + live database, the project turned out to be
> **mostly already built** (desktop features marked Complete; DB ~70% pre-migrated; RBAC, audit log,
> and a lesson-plan attachment→PDF system already present). This plan now describes only the
> **remaining delta** plus the web/mobile build, and reconciles with the canonical rule set in
> `School_Automation/.agents/rules/`.

---

## 0. Confirmed decisions

| Topic | Decision |
|---|---|
| Frontend (teachers/students) | One shared Blazor UI → Blazor Web App (browser) + MAUI Blazor Hybrid (mobile), on the existing API |
| Grading | A+ 90–100, A 80–89, B 70–79, C 60–69, D 50–59, F <50 |
| Fee model | FeeLedgerTable (monthly charge) + FeePaymentTable (payments). **Partial payments allowed** → running balance |
| Sections | First-class (`SectionTable`); incharge/roll/attendance/results/lesson-plans/section-notices are section-scoped |
| Incharge | One teacher per section; admin marks attendance as fallback when a section has no incharge |
| Assessments | Two spells (First/Final) + monthly tests; monthly tests are separate (no weighting), own report card |
| Attendance % | present ÷ distinct marked days for that section |
| Expenses | Keep; Revenue Report shows net (revenue − expenses) |
| Email | Skipped; printable credentials slip |
| Hosting | LAN only (config-driven) |
| Schema mgmt | SQL-first (hand-written, idempotent), then update EF models (DB-first) |
| Promotion | **Bulk next-year promotion**: promote a whole section, deselect held-back students; promoted students get a new next-year enrollment automatically; **struck-off** students kept in history but excluded from current views via enrollment status |
| Lesson plan files | Keep existing attachment→PDF system now; template-fill PDF is a future enhancement |
| RBAC | Adopt existing Role/Permission tables; "incharge" determined contextually by section assignment |
| Identifiers | Permanent registration number = login username; yearly roll number per section |

### Identifier formats
- **Registration number (permanent username):** `QAS-{ClassCode}-{AdmissionYear}-{Seq4}` e.g. `QAS-PRI01-2025-0042`. `Seq4` resets per ClassCode+year. Captured at first admission, never changes.
- **Roll number (yearly, per section):** `01, 02, 03…` regenerated each year per section.
- **Teacher username:** `QAS-TCH-{Seq3}` e.g. `QAS-TCH-005`.
- Initial password = the number; `UserTable.IsFirstLogin = 1` forces a change.

---

## 1. Architecture

```
School_Automation        → WPF desktop ADMIN app (raw ADO.NET). Mostly built; being extended.
School_Automation.Api    → ASP.NET Core 10 + EF Core (DB-first) + JWT. Real endpoints for auth, fees, results, notices, dashboard, attendance, lesson plans.
School_Automation.Shared → Razor Class Library: shared Blazor login + student/teacher portal pages + `SchoolApiClient`.
School_Automation.WebApp → Blazor Web App (browser) host referencing Shared, points at LAN API.
School_Automation.Mobile → MAUI Blazor Hybrid host referencing Shared (Windows/Android/iOS/Mac).
```
Canonical schema/migration authority: `School_Automation/.agents/rules/03-database-architecture.md` and `04-implementation-plan.md`.

---

## 2. Database — current state (verified live)

### Already present (do NOT recreate)
Enrollment-centric core (`EnrollmentTable` + operations keyed by `EnrollmentID`); concession + actual-fee columns on `EnrollmentTable`; `AttendanceTable.LeaveReason`/`LeaveType`; `AttendanceEditLog`; `ConcessionHistoryTable`; `FeeSettingsTable`; `TeacherSalaryStructure` + `SalaryTable.StructureID`; result/lesson-plan/notice approval + targeting columns; `PromotionHistoryTable`; `TeacherTable.InchargeClassID`; RBAC (`RoleTable`/`PermissionTable`/`RolePermissionTable`/`UserRoleTable`); `AuditLogTable`; `LessonPlanAttachmentTable` (original→PDF).

### Delta migration — APPLIED ✅ (`scripts/Phase2_Delta_Sections_Reg_Ledger.sql`, idempotent)
- `SectionTable` (ClassID, SectionName, InchargeTeacherID, IsActive) + one-incharge-per-teacher unique.
- `ClassTable.ClassCode` (+ unique); `StudentTable.RegistrationNumber` (+ unique).
- `EnrollmentTable.SectionID` (+FK), `LeftOn`, `LeftReason`.
- `TeacherAssignmentTable.SectionID` (+FK); unique rebuilt to include SectionID.
- `FeeLedgerTable` (BaseFee/ConcessionAmount/Fine/NetPayable persisted/AmountPaid/Status).
- `FeePaymentTable.LedgerID` (+FK); dropped one-payment-per-month unique (enables partial payments).
- `ResultTable`: `AssessmentType`, `MonthName`, `ReturnReason`; unique rebuilt to include AssessmentType+MonthName.
- `ResultRemarks`: `AssessmentType`, `MonthName`.
- `LessonPlanTable`: `SectionID` (+FK), `ReturnReason`. `NoticeBoardTable.SectionID` (+FK).
- `FeeSettingsTable.SetByAdminID`. Dropped empty/broken `FeeRecordTable`.

---

## 3. Remaining work (the delta) — build order

> Desktop first. Each item modifies an existing, already-"Complete" feature unless noted.

- **A. ✅ Sections + ClassCode (admin):** manage sections per class; set `ClassCode` per class. *(foundation for everything below)* — `ClassSectionManagement.*`.
- **B. ✅ Enrollment & approval:** registration number + login `QAS-{ClassCode}-{Year}-{Seq4}` (also username/password); teacher login `QAS-TCH-###`; mandatory section pick; per-section roll; fees+concession into `Actual*`; **Admission ledger seeded**. All transactional in `AdminDashboard.btnApproveStudent_Click`. *(Printable credentials slip still TODO.)*
- **C. ✅ Incharge assignment:** per section (one teacher ↔ one section), validated — Teachers panel writes `SectionTable.InchargeTeacherID`.
- **D. ✅ Fee management:** ledger generation, partial payments, defaulters/revenue on ledger; voucher/receipt PDF per row; auto late-fine via `FeeHelper.ApplyLateFines()`; net revenue subtracts `ExpenseTable`.
- **E. ✅ Attendance:** section-aware incharge flow + admin fallback (`AttendanceMarking.*` rewritten with class+section picker).
- **F. ✅ Results & assessments:** Assessment Type selector (First Spell / Final Spell / Monthly Test + month) in teacher entry and admin review.
- **G. ✅ Report cards:** section-aware PDFs with assessment type/month; per-section position.
- **H. ✅ Salary:** structure + increments + slip against existing tables.
- **I. ✅ Notices / Lesson plans:** 3-level notices (All/Class/Section); lesson plans include `SectionID`; teacher/student notice filters section-aware.
- **J. ✅ Promotion:** bulk next-year promotion with deselect, held-back, struck-off; `PromotionHistoryTable` + new enrollments.
- **K. ✅ API:** EF re-scaffolded from live DB; real controllers (Fee, Results, Notice, Dashboard, Attendance, LessonPlan, Auth).
- **L. ✅ Frontend:** `School_Automation.Shared` + `WebApp` + `Mobile` Blazor Hybrid; solution includes all projects.

---

## 4. Progress log
- ✅ Reviewed repo, EF models, API, MAUI, rules, memory-bank; reconciled plan with reality.
- ✅ DB backup `School_Automation_predelta_*.bak`.
- ✅ Delta migration applied + verified (11/11 checks OK).
- ✅ Debris removed (py scripts, temp-hash, fee_panel.txt, create_fee_table.sql).
- ✅ Item A: Classes & Sections + ClassCode admin UI (`ClassSectionManagement.*`, sidebar `Modal_ClassSections`).
- ✅ Item B: enrollment/approval → registration numbers, mandatory section, per-section roll, admission ledger seed; teacher `QAS-TCH-###`.
- ✅ Item C: section incharge assignment (`SectionTable.InchargeTeacherID`).
- ✅ Item D (core): fee subsystem refactored onto `FeeLedgerTable` (generate, partial pay, defaulters, revenue); `FeeHelper.cs` + Student/Admin dashboards migrated off the dropped `FeeRecordTable`.
- ✅ Fixed latent bugs: `e.YearID`→`e.AcademicYearID` (Admin results filter + Teacher review); Student fee history reads ledger.
- ✅ Item E (attendance, incharge flow): section-aware via `SectionTable.InchargeTeacherID`, roster by `SectionID`, `s.Status='FinalApproved'`, leave type/reason, edit log (`AttendanceEditLog` table-name bug fixed).
- ✅ Item H (salary): fixed broken `TeacherTable.UserID` joins + `Status='FinalApproved'`; wired the dead Salary sidebar nav; admin set-base + %/flat increments work; `AdminID=1` → `GetAdminUserId()`.
- ✅ WPF build green after A–E, H (0 errors).
- ✅ Item D (full): fee PDFs, auto late-fine, net-of-expenses revenue columns.
- ✅ Item E (admin fallback): `AttendanceMarking.*` rewritten — class+section picker, admin can mark when no incharge.
- ✅ Item F: monthly test assessment type in teacher entry + admin results filter.
- ✅ Item G: section-aware report cards with assessment/month on PDF.
- ✅ Item I: `NoticeManagement.*` admin posting; section-scoped notices + lesson plans.
- ✅ Item J: bulk promotion rewrite — promote/held-back/struck-off with correct fee structures.
- ✅ Item K: API EF re-scaffold + real endpoints (Attendance section-roster/mark, LessonPlan section filter, etc.).
- ✅ Item L: `School_Automation.Shared`, `WebApp`, `Mobile` Blazor Hybrid wired; `School_Automation.slnx` updated.
- ✅ All projects build: WPF, API, Shared, WebApp, Mobile (Windows target). API smoke-tested (login returns 401 for bad creds as expected).
