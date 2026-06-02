# System Architecture (Pointer)

> **Schema and migration details live in the rule book — not here.**  
> This file only covers stack and flow. Do not duplicate table/column lists in this file.

---

## Technology stack

- **Runtime:** .NET 10.0 Windows (WPF)
- **Language:** C# / XAML
- **Database client:** `Microsoft.Data.SqlClient` (v7.0.1)
- **PDF:** PDFsharp (v6.2.4)
- **Database:** Microsoft SQL Server (`School_Automation`)

---

## Data flow

```mermaid
graph TD
    UI[WPF Windows / XAML]
    CB[C# Code-Behind]
    SQL[Microsoft.Data.SqlClient]
    DB[(SQL Server)]
    PDF[ExamSchedulePdfGenerator]
    FS[File System]

    UI --> CB
    CB --> SQL
    SQL --> DB
    CB --> PDF
    PDF --> FS
```

---

## Canonical documentation (read before DB work)

| Topic | Location |
|-------|----------|
| **Database schema, ER, UI↔table mapping** | [.agents/rules/03-database-architecture.md](../.agents/rules/03-database-architecture.md) |
| **Migration order, WPF file checklist** | [.agents/rules/04-implementation-plan.md](../.agents/rules/04-implementation-plan.md) |
| **Screen ↔ feature registry** | [feature-map.md](./feature-map.md) |
| **UI/XAML patterns** | [ui-patterns.md](./ui-patterns.md) |
| **Design decisions** | [decisions.md](./decisions.md) |

---

## PDF generation

`ExamSchedulePdfGenerator` — watermark via WPF `RenderTargetBitmap` (12% opacity), PDFsharp export. No direct database access; receives in-memory rows from `ExamSchedule`.

---

## Environment

- **Entry:** `App.xaml` → `LandingPage.xaml`
- **Connection string:** Per-window (target: centralize in `DatabaseHelper`)
