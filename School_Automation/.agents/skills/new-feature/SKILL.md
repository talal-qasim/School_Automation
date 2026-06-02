---
name: new-feature
description: Use when the user wants to build a new feature, add a new page, create a new screen, or implement new functionality.
---

# Skill Protocol — Implementing New Features

Follow this strict step-by-step protocol whenever you are instructed to create, extend, or design new system features or visual pages.

---

## 🛠️ Step 1 — Review Memory Bank
Before writing any code or modifying existing layouts, read the central memory bank profiles to gain structural context:
- Database schema (canonical): [.agents/rules/03-database-architecture.md](../../rules/03-database-architecture.md)
- Migration plan: [.agents/rules/04-implementation-plan.md](../../rules/04-implementation-plan.md)
- Feature registration: [feature-map.md](../../../memory-bank/feature-map.md)
- Styling systems: [ui-patterns.md](../../../memory-bank/ui-patterns.md)

## 🔍 Step 2 — Scan for Reusable Layouts & Files
Verify if there are any existing partial views, styling brushes, connection classes, or code files that can be extended or reused, avoiding structural duplication.

## 📋 Step 3 — State the Plan & Obtain User Approval
Formulate a clear, step-by-step implementation plan outlining the exact files you intend to modify or create, and the C#/XAML patterns you plan to use. Wait for the user's explicit approval before writing any code.

## 🏗️ Step 4 — Build following Codebase Rules
Implement the feature according to the system styling guidelines:
- Architecture patterns: [.agents/rules/01-frontend-architecture.md](file:///d:/C%23/School_Automation/School_Automation/.agents/rules/01-frontend-architecture.md)
- Styling rules: [.agents/rules/02-ui-design-system.md](file:///d:/C%23/School_Automation/School_Automation/.agents/rules/02-ui-design-system.md)

## 🔄 Step 5 — Sync Memory Bank Profiles
Update [feature-map.md](file:///d:/C%23/School_Automation/School_Automation/memory-bank/feature-map.md) to register the new feature folder, its core functions, layout components, and completion status.

## 🧪 Step 6 — Write Verification E2E/Unit Test
Add a new E2E or C# unit testing spec sheet inside the `tests/` directory to automatically verify page loading, data validation, and database connection functions.
