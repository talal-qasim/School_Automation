const { chromium } = require('@playwright/test');
const fs = require('fs');
const path = require('path');

(async () => {
  console.log("Launching Microsoft Edge from host system...");
  let browser;
  try {
    browser = await chromium.launch({ 
      headless: true,
      channel: 'msedge'
    });
  } catch (e) {
    console.log("Edge failed, trying Google Chrome...");
    browser = await chromium.launch({ 
      headless: true,
      channel: 'chrome'
    });
  }

  const context = await browser.newContext({
    userAgent: 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36'
  });
  const page = await context.newPage();
  
  console.log("Navigating to Claude share link...");
  try {
    await page.goto('https://claude.ai/share/8d589b59-34ea-486d-b366-2f44b066ba80', { waitUntil: 'networkidle', timeout: 60000 });
    
    console.log("Waiting for 'Loading...' to disappear...");
    let loaded = false;
    for (let i = 0; i < 20; i++) {
      const text = await page.innerText('body');
      if (text.includes("Loading...")) {
        console.log(`[${i}] Still loading...`);
      } else {
        console.log("Loading text disappeared!");
        loaded = true;
        break;
      }
      await page.waitForTimeout(1000);
    }
    
    if (!loaded) {
      console.log("Warning: Loading did not disappear within 20s, proceeding anyway...");
    }

    // Extra sleep to ensure messages render completely
    console.log("Giving 5 more seconds for visual render...");
    await page.waitForTimeout(5000);
    
    const title = await page.title();
    console.log("Page Title loaded:", title);
    
    const bodyText = await page.innerText('body');
    const fullHtml = await page.content();
    
    const outputPathText = 'C:\\Users\\User\\.gemini\\antigravity\\brain\\d0978d90-61a0-4bc5-9f5b-acf3df77c5b4\\scratch\\claude_content.txt';
    const outputPathHtml = 'C:\\Users\\User\\.gemini\\antigravity\\brain\\d0978d90-61a0-4bc5-9f5b-acf3df77c5b4\\scratch\\claude_content.html';
    
    fs.mkdirSync(path.dirname(outputPathText), { recursive: true });
    fs.writeFileSync(outputPathText, bodyText);
    fs.writeFileSync(outputPathHtml, fullHtml);
    console.log("Successfully saved body text and HTML.");
  } catch (err) {
    console.error("Error during navigation/scraping:", err);
  } finally {
    if (browser) {
      await browser.close();
    }
  }
})();
