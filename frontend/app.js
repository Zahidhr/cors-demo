// ============================================
// CONFIGURATION
// ============================================
const API_BASE_URL = 'http://localhost:5001/api';
let sessionId = null;
let currentUsername = null;

// ============================================
// UTILITY FUNCTIONS
// ============================================

function log(message, type = 'info') {
    const logDiv = document.getElementById('consoleLog');
    const timestamp = new Date().toLocaleTimeString();
    const entry = document.createElement('div');
    entry.className = `log-entry log-${type}`;
    entry.innerHTML = `<strong>[${timestamp}]</strong> ${message}`;
    logDiv.insertBefore(entry, logDiv.firstChild);
    
    // Also log to browser console
    console.log(`[${timestamp}] ${message}`);
}

function clearLog() {
    document.getElementById('consoleLog').innerHTML = 
        '<div class="log-entry">Open browser DevTools (F12) - Network tab to see CORS headers!</div>';
}

function showDashboard() {
    document.getElementById('loginSection').style.display = 'none';
    document.getElementById('dashboardSection').style.display = 'block';
    document.getElementById('displayUsername').textContent = currentUsername;
}

function showLogin() {
    document.getElementById('loginSection').style.display = 'block';
    document.getElementById('dashboardSection').style.display = 'none';
    document.getElementById('balanceDisplay').textContent = 'Click "Check Balance"';
}

// ============================================
// API FUNCTIONS
// ============================================

async function login() {
    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;
    
    log(`Attempting login for user: ${username}`, 'info');
    log(`Making POST request to: ${API_BASE_URL}/login`, 'info');
    
    try {
        const response = await fetch(`${API_BASE_URL}/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ username, password })
        });
        
        log(`Response status: ${response.status}`, 'info');
        
        if (response.ok) {
            const data = await response.json();
            sessionId = data.sessionId;
            currentUsername = data.username;
            
            log(`Login successful! SessionId: ${sessionId.substring(0, 8)}...`, 'success');
            log(`Welcome ${currentUsername}!`, 'success');
            
            showDashboard();
        } else {
            log(`Login failed: ${response.status} ${response.statusText}`, 'error');
            alert('Login failed! Check credentials.');
        }
    } catch (error) {
        log(`CORS ERROR or Network Error: ${error.message}`, 'error');
        log(`This is likely a CORS issue! Check browser console and Network tab.`, 'error');
        alert('CORS Error! Check the console and README for instructions.');
    }
}

async function checkBalance() {
    if (!sessionId) {
        log('No session! Please login first.', 'error');
        return;
    }
    
    log(`Checking balance...`, 'info');
    log(`Making GET request to: ${API_BASE_URL}/balance`, 'info');
    log(`Sending Authorization header with session`, 'info');
    
    try {
        const response = await fetch(`${API_BASE_URL}/balance`, {
            method: 'GET',
            headers: {
                'Authorization': `Session ${sessionId}`,
                'Content-Type': 'application/json'
            }
        });
        
        log(`Response status: ${response.status}`, 'info');
        
        if (response.ok) {
            const data = await response.json();
            
            log(`Balance retrieved successfully!`, 'success');
            log(`Account: ${data.accountNumber} | Balance: $${data.balance.toLocaleString()}`, 'success');
            
            document.getElementById('balanceDisplay').innerHTML = `
                <div><strong>Account:</strong> ${data.accountNumber}</div>
                <div><strong>Balance:</strong> $${data.balance.toLocaleString()}</div>
            `;
        } else {
            log(`Failed to get balance: ${response.status}`, 'error');
            alert('Failed to get balance. Session may have expired.');
        }
    } catch (error) {
        log(`Error: ${error.message}`, 'error');
        alert('Error checking balance! Check console.');
    }
}

async function transferMoney() {
    if (!sessionId) {
        log('No session! Please login first.', 'error');
        return;
    }
    
    const toAccount = document.getElementById('toAccount').value;
    const amount = parseFloat(document.getElementById('amount').value);
    
    if (!toAccount || amount <= 0) {
        alert('Please enter valid account and amount');
        return;
    }
    
    log(`Initiating transfer: $${amount} to ${toAccount}`, 'info');
    log(`Making POST request to: ${API_BASE_URL}/transfer`, 'info');
    log(`This is a "complex" request - may trigger CORS preflight!`, 'warning');
    
    try {
        const response = await fetch(`${API_BASE_URL}/transfer`, {
            method: 'POST',
            headers: {
                'Authorization': `Session ${sessionId}`,
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                toAccount: toAccount,
                amount: amount
            })
        });
        
        log(`Response status: ${response.status}`, 'info');
        
        if (response.ok) {
            const data = await response.json();
            
            log(`Transfer successful!`, 'success');
            log(`Transaction ID: ${data.transactionId}`, 'success');
            log(`New balance: $${data.newBalance.toLocaleString()}`, 'success');
            
            alert(`Transfer successful!\nNew balance: $${data.newBalance.toLocaleString()}`);
            
            // Refresh balance
            checkBalance();
        } else {
            const errorData = await response.json().catch(() => ({}));
            log(`Transfer failed: ${errorData.error || response.statusText}`, 'error');
            alert(`Transfer failed: ${errorData.error || 'Unknown error'}`);
        }
    } catch (error) {
        log(`Error: ${error.message}`, 'error');
        alert('Error during transfer! Check console.');
    }
}

async function deleteAccount() {
    if (!sessionId) {
        log('No session! Please login first.', 'error');
        return;
    }
    
    if (!confirm('This will demonstrate a DELETE request with preflight. Continue?')) {
        return;
    }
    
    log(`Attempting to delete account (DEMO)`, 'warning');
    log(`Making DELETE request to: ${API_BASE_URL}/account`, 'warning');
    log(`Watch Network tab for OPTIONS preflight request!`, 'warning');
    
    try {
        const response = await fetch(`${API_BASE_URL}/account`, {
            method: 'DELETE',
            headers: {
                'Authorization': `Session ${sessionId}`,
                'Content-Type': 'application/json'
            }
        });
        
        log(`Response status: ${response.status}`, 'info');
        
        if (response.ok) {
            const data = await response.json();
            log(`${data.message}`, 'success');
            alert('Account deletion simulated (no actual deletion)');
        } else {
            log(`Delete failed: ${response.status}`, 'error');
        }
    } catch (error) {
        log(`Error: ${error.message}`, 'error');
    }
}

function logout() {
    log(`Logging out user: ${currentUsername}`, 'info');
    sessionId = null;
    currentUsername = null;
    showLogin();
    log(`Logged out successfully`, 'success');
}

// ============================================
// INITIALIZATION
// ============================================
log('App initialized. Backend should be running on http://localhost:5000', 'info');
log('Follow the README phases to learn CORS step by step!', 'info');