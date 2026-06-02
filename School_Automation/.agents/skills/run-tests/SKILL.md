---
name: run-tests
description: Use when the user says run tests, test everything, verify features, automate testing, or check if everything works.
---

# Skill Protocol — Running Test Verification Suite

Follow this protocol to execute testing processes, generate reports, and clean up testing artifacts.

---

## 🚀 Step 1 — Execute Test Verification Command
Run the primary automated test script:
```bash
npm run test:all
```
This triggers the multi-suite bash command checking unit tests (if any) and Playwright E2E suites.

## 📊 Step 2 — Generate Detailed Results Summary
Analyze the test output logs and report status on a per-feature basis, indicating whether the verification passed or failed.

## 🧹 Step 3 — Ensure Artifact & Session Cleanup
Verify that all runtime test-reports, logs, screenshots, and database mock records generated during the test have been cleanly expunged.

---

## 📝 Test Spec Template (with afterAll Database Cleanup)
New E2E test files must follow this clean execution lifecycle template:
```typescript
import { test, expect } from '@playwright/test';

test.describe('Feature Enrollment E2E Test', () => {
    // Keep track of IDs created to run dynamic API cleanups
    const createdIds: number[] = [];

    test.beforeEach(async ({ page }) => {
        await page.goto('/');
    });

    test('Verify form validation and submission', async ({ page }) => {
        // Sample execution using data-testid hooks
        await page.getByTestId('txtFullName').fill('Test User');
        await page.getByTestId('btnSubmit').click();
        
        // Assertions
        await expect(page.getByTestId('lblSuccess')).toBeVisible();
    });

    test.afterAll(async () => {
        // Run database cleanups via mock API request endpoints
        for (const id of createdIds) {
            console.log(`Cleaning up test record ID: ${id}`);
            // Example: await deleteRecordFromDb(id);
        }
    });
});
```
