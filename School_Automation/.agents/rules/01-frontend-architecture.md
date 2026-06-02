---
trigger: always_on
description: Rules for frontend structure, WPF/XAML component architecture, state management, and data fetching conventions.
---

# WPF & Frontend Architecture Rules

These rules establish standard architectural guidelines for WPF Windows, code-behind pages, database connectivity, and C# coding standards in the School Automation system.

---

## 📂 Project Folder Structure
The codebase consists of a single WPF executable structure at the root level of `School_Automation/`:
- **`App.xaml` & `App.xaml.cs`**: Application-wide initialization and resources.
- **`LandingPage.xaml` & `LandingPage.xaml.cs`**: Entry-point navigation screen.
- **`MainWindow.xaml` & `MainWindow.xaml.cs`**: Admission forms and student registration views.
- **`TeacherForm.xaml` & `TeacherForm.xaml.cs`**: Enrollment form for school teachers (registers a `TeacherRegistration` Window).
- **`AdminLogin.xaml` & `AdminLogin.xaml.cs`**: Admin authentication portal.
- **`AdminDashboard.xaml` & `AdminDashboard.xaml.cs`**: Statistical dashboard, grid view managers, and student/teacher approval panels.
- **`ExamSchedule.xaml` & `ExamSchedule.xaml.cs`**: Exam timetable creator and DB synchronization screen.
- **`ExamSchedulePdfGenerator.xaml.cs`**: PDFsharp document generator helper.
- **`Logo (White background).png`**: The primary branding logo.

---

## 🎨 WPF Component & XAML Rules
1. **Window Naming & XAML Files**: All windows must have a matching `.xaml` (markup) and `.xaml.cs` (code-behind) file.
2. **Partial Classes**: Windows must be declared as `public partial class Name : Window` matching their XAML configuration:
   ```xml
   <Window x:Class="School_Automation.Name" ...>
   ```
3. **Control Element Identification**: Every interactive control (Button, TextBox, ComboBox, DatePicker) must use standard camelCase prefix tags:
   - TextBox: `txt` (e.g., `txtFullName`)
   - ComboBox: `cmb` (e.g., `cmbClass`)
   - Button: `btn` (e.g., `btnSubmit`)
   - DatePicker: `dp` (e.g., `dpDOB`)
   - CheckBox: `chk` (e.g., `chkIsOff`)
   - DataGrid: `dg` (e.g., `dgMain`)
   - TextBlock: `txt` or descriptive labels (e.g., `txtGridTitle`)

---

## ⚙️ State & Data Flow Approach
- **Direct Database Fetching**: The application interacts directly with an MS SQL Server LocalDB via standard ADO.NET database connections (`Microsoft.Data.SqlClient`).
- **Connection Strings**: The connection string is locally defined inside each Window class:
  ```csharp
  private string connectionString = @"Server=LAPTOP-8NP4ITT7;Database=School_Automation;Integrated Security=True;TrustServerCertificate=True;";
  ```
- **Transaction Flow**:
  1. Open a new `SqlConnection` using C# `using` blocks to ensure proper disposal.
  2. Instantiate a `SqlCommand` with safe parameterized values (`cmd.Parameters.AddWithValue`) to prevent SQL Injection.
  3. Execute via `ExecuteNonQuery`, `ExecuteScalar` (for new IDs), or fill a `DataTable` via `SqlDataAdapter` for binding.
  4. Bind datasets directly to UI components using standard WPF bindings (`dgMain.ItemsSource = dt.DefaultView`).

---

## 🗄️ Database & Schema
- **Canonical schema and ER diagrams:** [.agents/rules/03-database-architecture.md](./03-database-architecture.md)
- **Migration order and WPF checklist:** [.agents/rules/04-implementation-plan.md](./04-implementation-plan.md)
- Do not use removed `database_schema.md` or duplicate table lists in `memory-bank/architecture.md`.

---

## 🚫 Forbidden Patterns & Architectural Anti-Patterns
- **NO Raw SQL Concatenation**: Concatenating variables directly inside SQL query strings is strictly forbidden. Parameterized SQL queries must be used under all circumstances.
- **NO Missing Resource Disposals**: database connection objects, command handles, and output streams MUST be enclosed in C# `using` statements to prevent resource leakage.
- **NO Direct Hardcoded SQL credentials**: Use `Integrated Security=True` (Windows Authentication) rather than embedding plain database usernames/passwords in the codebase.
- **NO Thread-Blocking PDF Generation**: Large PDF exports should not freeze the UI; ensure proper error-catching dialogs are present during file generation.
