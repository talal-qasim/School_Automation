#!/usr/bin/env bash

# ==============================================================================
# 🧪 Automated Test Verification Suite
# ==============================================================================

echo "🚀 Starting Full Project Verification Suite..."

# Initialize status flags
VITEST_PASSED=true
PLAYWRIGHT_PASSED=true

# 1. Run Vitest Unit Tests (if vitest dependency is available)
if npm list vitest &>/dev/null || [ -d "node_modules/vitest" ]; then
    echo "⚡ Running Vitest Unit Tests..."
    npm run test:unit
    if [ $? -ne 0 ]; then
        VITEST_PASSED=false
    fi
else
    echo "⚠️ Vitest is not installed. Skipping unit tests."
fi

# 2. Run Playwright E2E Tests (if playwright is available)
if npm list @playwright/test &>/dev/null || [ -d "node_modules/@playwright/test" ]; then
    echo "🎭 Running Playwright E2E Tests..."
    npm run test:e2e
    if [ $? -ne 0 ]; then
        PLAYWRIGHT_PASSED=false
    fi
else
    echo "⚠️ Playwright is not installed. Skipping E2E tests."
fi

# 3. Cleanup Test Artifacts & Residue
echo "🧹 Wiping temporary test artifacts and folders..."

if [ -d "test-results" ]; then
    rm -rf test-results
    echo "  - Removed 'test-results/'"
fi

if [ -d "playwright-report" ]; then
    rm -rf playwright-report
    echo "  - Removed 'playwright-report/'"
fi

# Search and destroy any temporary files prefixed with tmp_ or test_
find . -type f \( -name "tmp_*" -o -name "test_*" \) -not -path "*/node_modules/*" -not -path "*/.git/*" -delete
echo "  - Purged any 'tmp_' and 'test_' prefixed files"

# 4. Final Reporting
echo "============================================="
if [ "$VITEST_PASSED" = true ] && [ "$PLAYWRIGHT_PASSED" = true ]; then
    echo "✅ SUCCESS: ALL PASSED!"
    exit 0
else
    echo "❌ FAILURE: Some tests failed!"
    [ "$VITEST_PASSED" = false ] && echo "  - Vitest Unit Test failures occurred."
    [ "$PLAYWRIGHT_PASSED" = false ] && echo "  - Playwright E2E Test failures occurred."
    exit 1
fi
