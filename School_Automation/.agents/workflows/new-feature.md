---
description: Standard workflow execution path for creating a new feature in the School Automation codebase.
---

# Workflow — Implementing New Codebase Features

Follow this workflow strictly to guide the user from feature concept to execution, testing, and memory synchronization.

---

## 📋 Steps & Protocol Execution

1. **Rule Book & Memory Bank**: Read [.agents/rules/03-database-architecture.md](../rules/03-database-architecture.md), [04-implementation-plan.md](../rules/04-implementation-plan.md), [feature-map.md](../../memory-bank/feature-map.md), and [ui-patterns.md](../../memory-bank/ui-patterns.md).
2. **Directory & Workspace Scan**: Scan the root workspace folder to verify current XAML and C# files.
3. **Clarify Concept**: Prompt the user to specify what feature, view, or database action they would like to implement.
4. **Draft Technical Plan**: Propose a modular, step-by-step layout of changes, explicitly identifying:
   - C# and XAML files that need to be created or modified
   - Specific UI patterns to copy from [ui-patterns.md](file:///d:/C%23/School_Automation/School_Automation/memory-bank/ui-patterns.md)
   - Parameterized DB operations that must be handled safely
5. **Request Approval**: Stop execution and wait for the user to review and explicitly approve your plan.
6. **Code Construction**: Once approved, build the layouts following styling and architectural rules:
   - [.agents/rules/01-frontend-architecture.md](file:///d:/C%23/School_Automation/School_Automation/.agents/rules/01-frontend-architecture.md)
   - [.agents/rules/02-ui-design-system.md](file:///d:/C%23/School_Automation/School_Automation/.agents/rules/02-ui-design-system.md)
7. **Sync Feature Map**: Update [feature-map.md](file:///d:/C%23/School_Automation/School_Automation/memory-bank/feature-map.md) to register the newly completed modules.
8. **Test Automation**: Create a corresponding test suite inside the `tests/` directory following the E2E or unit templates.
9. **Final Verification**: Run `npm run test:all` to verify that your new features do not trigger regressions, and report the results to the user.
