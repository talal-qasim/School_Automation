# School Automation Memory System (AGENTS.md)

Welcome to the School Automation project. This memory and consistency system helps you navigate, develop, and maintain the codebase.

---

## 🛠️ Tech Stack
- **Framework**: Windows Presentation Foundation (WPF) Desktop Application
- **Runtime**: .NET 10.0 (net10.0-windows)
- **Language**: C# 10 / XAML
- **Database Access**: Microsoft.Data.SqlClient (v7.0.1)
- **PDF Generation**: PDFsharp (v6.2.4) with custom watermark rendering and font resolving
- **Database**: MS SQL Server (Integrated Security=True; TrustServerCertificate=True)

---

## 📜 Development Guidelines & Rules

### 1. Pre-Development Workflow
> [!IMPORTANT]
> **Always Read the Rule Book and Memory Bank First**
> Before writing any code or proposing design changes, you MUST read:
> 1. [03-database-architecture.md](.agents/rules/03-database-architecture.md) — canonical schema, ER, UI↔table mapping
> 2. [04-implementation-plan.md](.agents/rules/04-implementation-plan.md) — migration order and WPF checklist
> 3. [feature-map.md](memory-bank/feature-map.md) — screens and feature status
> 4. [ui-patterns.md](memory-bank/ui-patterns.md) — XAML/C# UI patterns
> 5. [architecture.md](memory-bank/architecture.md) — stack and data flow (pointer only; no duplicate schema)

### 2. Design Consistency & UI Code Reuse
- **Never Duplicate Components/Windows**: Reuse existing WPF Views/Windows (`LandingPage`, `MainWindow`, `TeacherRegistration`, `AdminLogin`, `AdminDashboard`, `ExamSchedule`) for relevant flows.
- **Never Hardcode Colors**: Use the established color system brushes in your XAML styling:
  - Primary Purple: `#3C3489` (Header & Admin brand color)
  - Soft Lavender Background: `#F0EFF8`
  - Soft Lilac Text/FG: `#EEEDFE`
  - Gray Border: `#E0DEEB`
  - Accent Button Hover Border: `#D6D3F5`

### 3. Post-Development Workflow
- **Update the Rule Book first** for any schema or query change: `.agents/rules/03-database-architecture.md` and `04-implementation-plan.md` if phases shift.
- **Update the Memory Bank** for UI/features: `memory-bank/feature-map.md`, `ui-patterns.md`, `decisions.md` as needed.
- **Implement E2E/Unit Tests**: Every new feature or workflow needs a testing script file located at `tests/[feature-name].spec.ts` (Playwright E2E format) and/or a C# MSTest/xUnit unit test.
- **State Your Plan First**: Before executing any code, state your planned architecture/implementation details and wait for explicit USER approval.
- **TypeScript/C# Safety**:
  - Never use the `any` keyword in TypeScript test files.
  - Write strongly typed C# models and parameters (never use raw SQL command string interpolation; always use parameterized `SqlCommand.Parameters.AddWithValue`).
