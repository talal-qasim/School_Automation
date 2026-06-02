# Application Feature Map

Screen registry and status. **Schema, columns, and migration order:** see [.agents/rules/03-database-architecture.md](../.agents/rules/03-database-architecture.md) and [.agents/rules/04-implementation-plan.md](../.agents/rules/04-implementation-plan.md).

---

## Features

### 1. Unified Navigation Portal
- **Files:** `LandingPage.xaml`, `LandingPage.xaml.cs`
- **Description:** Hub for Student registration, Teacher enrollment, Admin login.
- **Database:** None
- **Status:** `Complete`

### 2. Student Admission Registration
- **Files:** `MainWindow.xaml`, `MainWindow.xaml.cs`
- **Description:** Student biographical form, class selection, photo upload, pending approval.
- **Database:** `ClassTable` (read), `StudentTable` (identity insert), `EnrollmentTable` (active-year class placement, `Status='Pending'`)
- **Status:** `Complete`

### 3. Teacher Enrollment Registration
- **Files:** `TeacherForm.xaml`, `TeacherForm.xaml.cs` (`TeacherRegistration`)
- **Description:** Teacher application with CV upload, pending approval.
- **Database:** `TeacherTable` (insert with `CVPath`, `Email`, `Status='Pending'`)
- **Status:** `Complete`

### 4. Administrative Security Portal
- **Files:** `AdminLogin.xaml`, `AdminLogin.xaml.cs`
- **Description:** Admin login against `UserTable`.
- **Database:** `UserTable` (`Role = 'Admin'`)
- **Security:** BCrypt verify with legacy plaintext fallback and re-hash on successful login.
- **Status:** `Complete`

### 5. Admin Control Dashboard
- **Files:** `AdminDashboard.xaml`, `AdminDashboard.xaml.cs`
- **Description:** Metrics, student/teacher grids, approve/reject, credential email, navigation to sub-modules.
- **Database:** `StudentTable`, `EnrollmentTable`, `TeacherTable`, `ClassTable`, `UserTable` (BCrypt account insert on approve)
- **Status:** `Complete`

### 6. Academic Year Management
- **Files:** `AcademicYear.xaml`, `AcademicYear.xaml.cs`
- **Description:** Add years, set one active year for assignments and enrollments.
- **Database:** `AcademicYearTable` (`YearID`, `YearName`, `StartDate`, `EndDate`, `IsActive`)
- **Status:** `Complete`

### 7. Teacher Assignment
- **Files:** `TeacherAssignment.xaml`, `TeacherAssignment.xaml.cs`
- **Description:** Assign teacher to class + subject for active academic year.
- **Database:** `TeacherAssignmentTable` (`YearID` FK), `TeacherTable`, `ClassTable`, `SubjectTable`, `AcademicYearTable`
- **Status:** `Complete`

### 8. Dynamic Exam Timetable Editor
- **Files:** `ExamSchedule.xaml`, `ExamSchedule.xaml.cs`
- **Description:** Build exam schedule grid, save to DB, export PDF.
- **Database:** `ClassTable`, `SubjectTable`, `ExamScheduleTable` (bulk insert with active `AcademicYearID`)
- **Status:** `Complete`

### 9. Watermarked PDF Schedule Generator
- **Files:** `ExamSchedulePdfGenerator.xaml.cs`
- **Description:** PDFsharp A4 export with logo watermark.
- **Database:** None (in-memory rows from `ExamSchedule`)
- **Status:** `Complete`

---

### 10. Attendance Marking
- **Files:** `AttendanceMarking.xaml`, `AttendanceMarking.xaml.cs`
- **Database:** `AttendanceTable`, `EnrollmentTable` (MERGE by date)
- **Status:** `Complete`

### 11. Results Entry & Approval
- **Files:** `ResultsEntry.xaml`, `ResultsEntry.xaml.cs`
- **Database:** `ResultTable` (enter Pending, admin approves)
- **Status:** `Complete`

### 12. Fee Collection
- **Files:** `FeeCollection.xaml`, `FeeCollection.xaml.cs`
- **Database:** `FeePaymentTable`, `EnrollmentTable`
- **Status:** `Complete`

### 13. Teacher Salary
- **Files:** `SalaryPayment.xaml`, `SalaryPayment.xaml.cs`
- **Database:** `SalaryTable`
- **Status:** `Complete`

### 14. School Expenses
- **Files:** `ExpenseEntry.xaml`, `ExpenseEntry.xaml.cs`
- **Database:** `ExpenseTable`
- **Status:** `Complete`

### 15. Student Promotion
- **Files:** `StudentPromotion.xaml`, `StudentPromotion.xaml.cs`
- **Database:** `PromotionTable`, `EnrollmentTable` (records promotion, then moves the active enrollment to the next class)
- **Prerequisite:** Run `scripts/SetClassPromotionChain.sql` for `ClassTable.NextClassID`
- **Status:** `Complete`

## Deferred

| Feature | Notes |
|---------|--------|
| Quiz / leads | Phase 3 public product — tables not created |
| React API portal | Phase 2+ per Rule 04 |
