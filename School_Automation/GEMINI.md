# Antigravity Rules Overrides (GEMINI.md)

This file contains highest-priority rules and instructions specifically for the Antigravity agent when working on the School Automation project.

---

## 🚀 Execution & Communication Rules

### 1. Transparency & Planning
- **Explain Before Action**: Always explain what you are about to do and which files you will create/modify BEFORE doing it.
- **Explicit Approval for Deletions**: Never delete any C# source code, XAML UI files, database connection profiles, or asset files without asking for confirmation and receiving explicit USER approval.
- **Search Before Creation**: If you are unsure whether a WPF component, control, style, or utility class exists, search the repository first before writing a new one.

### 2. Testing Procedures
- **Test All Command**: When asked to run tests or verify that everything is working, execute the following command:
  ```bash
  npm run test:all
  ```
- **Playwright Execution**: Playwright E2E tests are located under the `tests/` directory and can be executed via:
  ```bash
  npm run test:e2e
  ```

### 3. State Syncing
- **Schema / migration changes**: Update `.agents/rules/03-database-architecture.md` and `04-implementation-plan.md` first (canonical rule book). Do not recreate `database_schema.md`.
- **Feature / UI changes**: Update `memory-bank/feature-map.md`, `ui-patterns.md`, or `decisions.md` as needed.
- **Do not duplicate** full table/column lists in `memory-bank/architecture.md` — that file is a pointer only.
