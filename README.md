# CORS Demo - Bank Transfer Simulator

A hands-on project to understand **Cross-Origin Resource Sharing (CORS)** in ASP.NET Core.

## What You'll Learn

- See CORS errors in action
- Understand Origin, preflight, and CORS headers
- Configure CORS properly in ASP.NET Core
- Test with credentials (sessions/cookies)
- See OPTIONS preflight requests

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- VS Code with Live Server extension (or any static file server)

### Step 1: Run the Backend
```bash
cd backend/CorsDemo
dotnet run
```

Backend will run on: `http://localhost:5001`

### Step 2: Run the Frontend

Open `frontend/index.html` with Live Server (right-click → Open with Live Server)

Frontend will run on: `http://localhost:3000` or `http://127.0.0.1:5500`

---

## Learning Phases

### **Phase 1: See CORS Blocking** (5 mins)

**Goal:** See the actual CORS error

1. In `backend/Program.cs`, **comment out ALL CORS configuration**:
```csharp
// Comment everything related to CORS
// builder.Services.AddCors(...);
// app.UseCors(...);
```

2. Restart backend: `dotnet run`
3. Try to login on frontend
4. **Open browser DevTools (F12) → Console tab**

**Expected Result:**
```
Access to fetch at 'http://localhost:5001/api/login' from origin 
'http://localhost:3000' has been blocked by CORS policy: No 
'Access-Control-Allow-Origin' header is present on the requested resource.
```

**What's happening:**
- Browser sees request from `localhost:3000` to `localhost:5001` (different origins)
- Server doesn't send CORS headers
- Browser BLOCKS reading the response

---

### **Phase 2: Allow All Origins** (5 mins)

**Goal:** See it work, but understand why it's dangerous

1. In `backend/Program.cs`, **enable Phase 2 CORS**:
```csharp
// PHASE 2: DANGEROUS - Allow ALL origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Apply it
app.UseCors("AllowAll");
```

2. Restart backend
3. Try login again

**Expected Result:**
- Login works!
- Check Network tab → Response Headers:
```
Access-Control-Allow-Origin: *
```

**Why it's dangerous:**
- `*` means ANY website can call your API
- Malicious sites can make requests with user's credentials
- Never use in production with sensitive data!

---

### **Phase 3: Specific Origin with Credentials** (10 mins)

**Goal:** Proper CORS configuration

1. In `backend/Program.cs`, **enable Phase 3 CORS**:
```csharp
// PHASE 3: SAFE - Allow specific origin with credentials
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:3000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // Important for cookies/auth!
    });
});

app.UseCors("AllowFrontend");
```

2. Restart backend
3. Test all features: Login, Check Balance, Transfer

**Check Network Tab → Response Headers:**
```
Access-Control-Allow-Origin: http://localhost:3000
Access-Control-Allow-Credentials: true
Access-Control-Allow-Methods: GET, POST, DELETE, ...
Access-Control-Allow-Headers: Content-Type, Authorization, ...
```

**This is production-ready CORS!**

---

### **Phase 4: See Preflight in Action** (5 mins)

**Goal:** Understand OPTIONS preflight request

1. Login and click **"Delete Account"** button
2. **Open DevTools → Network tab BEFORE clicking**
3. Click "Delete Account"
4. **Look for TWO requests:**

**Request 1: OPTIONS (Preflight)**
```
Request Method: OPTIONS
Request Headers:
  Origin: http://localhost:3000
  Access-Control-Request-Method: DELETE
  Access-Control-Request-Headers: authorization, content-type
```

**Request 2: DELETE (Actual)**
```
Request Method: DELETE
Request Headers:
  Authorization: Session xxxxx
```

**Why preflight?**
- DELETE is a "complex" method
- Browser asks permission FIRST (OPTIONS)
- Server responds with allowed origins/methods
- Only then browser sends actual DELETE

---

## Things to Observe

### In Browser Console:
- CORS errors (Phase 1)
- Successful requests (Phase 2 & 3)

### In Network Tab:
- Request headers: `Origin`
- Response headers: `Access-Control-Allow-*`
- Preflight OPTIONS requests
- Request/Response timing

### In Backend Console:
- Logs for each API call
- Session IDs
- Transaction details

---

## Key Takeaways

1. **CORS is browser-enforced**, not server-enforced
2. **Same-Origin Policy** blocks reading cross-origin responses
3. **Preflight (OPTIONS)** checks permission before dangerous requests
4. **AllowAnyOrigin()** cannot be used with **AllowCredentials()**
5. **WithOrigins()** is safer - specify exact allowed origins

---

## Experiment Ideas

1. **Change frontend port** to `3001` - see CORS block it
2. **Remove AllowCredentials()** - session won't work
3. **Change WithOrigins** to wrong domain - see it fail
4. **Try POST without preflight** - compare with DELETE

---

## Further Learning

- **CORS MDN Docs:** https://developer.mozilla.org/en-US/docs/Web/HTTP/CORS
- **ASP.NET Core CORS:** https://learn.microsoft.com/en-us/aspnet/core/security/cors

---

## Troubleshooting

**Backend not starting?**
```bash
dotnet clean
dotnet build
dotnet run
```

**Frontend not on port 3000?**
- Check Live Server settings in VS Code
- Or manually update port in `app.js`

**Still seeing CORS errors?**
- Make sure correct CORS policy is enabled in `Program.cs`
- Check frontend is actually on `localhost:3000`
- Clear browser cache (Ctrl+Shift+Delete)

---

## Test Credentials
```
Username: zahid  | Password: password123 | Balance: $50,000
Username: john   | Password: pass456     | Balance: $30,000
```

---

Happy Learning!
