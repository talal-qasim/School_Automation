---
description: Automated test workflow for running, verifying, cleaning up, and logging test-suite executions.
---

# Workflow — Run Test suite

Use this workflow to perform full regression verification, clean up residual files, and present metrics reports.

---

## 📋 Steps & Protocol Execution

1. **Trigger Multi-Suite Verification**: Execute `npm run test:all` in the project terminal.
2. **Tabulate Performance Results**: Parse the output of Vitest/xUnit (unit) and Playwright (E2E) to map failures or success metrics to individual features:
   - Student Admission Form
   - Teacher Registration Page
   - Admin Login Credentials
   - Statistics Dashboard
   - Exam Timetable Scheduler
   - Watermarked PDF Report Generation
3. **Session Cleansing & Artifact Purging**: Ensure that temporary test databases, `.tmp` documents, or testing screenshots are completely wiped out from the workspace directories.
4. **Present Executive Metrics Summary**: Log a concise, high-visibility outcome report to the user:
   - "Tests Completed: X of Y Passing (Z Failed)"
   - Details of any issues encountered and their corrective paths.
