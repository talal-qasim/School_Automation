const API_URL = 'http://localhost:5159/api';

async function testLogin(username) {
  console.log(`\nTesting Login for ${username}...`);
  try {
    const loginRes = await fetch(`${API_URL}/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ Username: username, Password: '123456' })
    });
    
    if (!loginRes.ok) {
      console.log(`Login failed for ${username}:`, await loginRes.text());
      return;
    }
    
    const loginData = await loginRes.json();
    console.log(`Login successful for ${username}! Role: ${loginData.role}`);
  } catch(e) {
    console.log(`Error testing ${username}:`, e.message);
  }
}

async function runAll() {
  await testLogin('faizanali@qasschoolsystem');
  await testLogin('syedqasimali@qasschoolsystem');
  await testLogin('admin');
}

runAll().catch(console.error);
