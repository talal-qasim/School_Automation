const puppeteer = require('puppeteer');

(async () => {
  console.log("Launching browser...");
  const browser = await puppeteer.launch({ headless: true });
  const page = await browser.newPage();

  console.log("Navigating to http://localhost:5173/ ...");
  await page.goto('http://localhost:5173/');

  console.log("Filling login form...");
  await page.waitForSelector('input[type="text"]');
  await page.type('input[type="text"]', 'faizanali@qasschoolsystem');
  await page.type('input[type="password"]', '123456');

  console.log("Clicking submit...");
  await page.click('button[type="submit"]');

  // Wait for network response or text
  console.log("Waiting for network or error...");
  await new Promise(r => setTimeout(r, 2000));
  
  const bodyText = await page.evaluate(() => document.body.innerText);
  
  if (bodyText.includes("Invalid username or password")) {
    console.log("ERROR: Invalid username or password displayed on UI!");
  } else if (bodyText.includes("Cannot connect to the server")) {
    console.log("ERROR: Cannot connect to the server displayed on UI (CORS/Network error)!");
  } else if (bodyText.includes("Welcome back")) {
    console.log("SUCCESS: Logged in and reached the dashboard!");
  } else {
    console.log("UNKNOWN STATE. Page text snippet:");
    console.log(bodyText.substring(0, 500));
  }
  
  // also check console errors
  page.on('console', msg => console.log('PAGE LOG:', msg.text()));

  await browser.close();
})();
