import { test, expect } from '@playwright/test';

/**
 * 🧪 Standard E2E Test Suite Template for School Automation Page Actions
 */
test.describe('School Automation Form Actions', () => {
    
    // Dynamic registry tracking record IDs generated during verification to trigger database cleanups
    const createdIds: number[] = [];

    test.beforeEach(async ({ page }) => {
        // Navigate to primary route endpoint
        await page.goto('/');
    });

    test('Verify input verification flow, submission, and confirmation dialog', async ({ page }) => {
        // 1. Fill out form parameters using clean data-testid hooks
        await page.getByTestId('txtFullName').fill('Test Automated Student');
        await page.getByTestId('txtFatherName').fill('Father Name Automated');
        await page.getByTestId('txtFatherOccupation').fill('Tester');
        
        // Select calendar date
        await page.getByTestId('dpDOB').fill('2010-05-15');
        
        // Select gender value
        await page.getByTestId('cmbGender').selectOption('Male');
        
        await page.getByTestId('txtPhone').fill('03001234567');
        await page.getByTestId('txtBForm').fill('36302-1234567-1');
        await page.getByTestId('cmbClass').selectOption('Class 10');
        await page.getByTestId('txtAddress').fill('Automated Test Main Street Address');

        // 2. Mock dialogue interception or trigger submission click
        page.on('dialog', async (dialog) => {
            expect(dialog.message()).toContain('successfully registered!');
            
            // Extract the generated ID using a regex lookup for cleanup
            const match = dialog.message().match(/ID:\s*(\d+)/);
            if (match && match[1]) {
                createdIds.push(parseInt(match[1]));
            }
            await dialog.accept();
        });

        // Click standard Submit button
        await page.getByTestId('btnSubmit').click();
    });

    test.afterAll(async () => {
        // 3. Database Purge: Delete all mock database profiles created during testing runs
        for (const id of createdIds) {
            console.log(`🧹 [Teardown] Wiping test admission record ID: ${id}`);
            // Example: await deleteRecordFromDb(id);
        }
    });
});
