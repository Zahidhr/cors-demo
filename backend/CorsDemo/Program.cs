var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

// ============================================
// CORS CONFIGURATION - This is what we'll experiment with!
// ============================================

// PHASE 1: NO CORS - Uncomment to see CORS blocking in action
// (Keep this commented initially to see the error)

// PHASE 2: DANGEROUS - Allow ALL origins (we'll try this)
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowAll", policy =>
//     {
//         policy.AllowAnyOrigin()
//               .AllowAnyMethod()
//               .AllowAnyHeader();
//     });
// });

// PHASE 3: SAFE - Allow specific origin with credentials
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowFrontend", policy =>
//    {
//        policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:3000")
//              .AllowAnyMethod()
//              .AllowAnyHeader()
//              .AllowCredentials(); // Important for cookies!
//    });
//});

var app = builder.Build();

// Enable Swagger for API testing
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

// ============================================
// APPLY CORS POLICY
// ============================================
app.UseCors("AllowAll");      // For Phase 2
//app.UseCors("AllowFrontend");    // For Phase 3

// ============================================
// IN-MEMORY DATA STORE (Simple bank simulation)
// ============================================
var users = new Dictionary<string, User>
{
    ["zahid"] = new User
    {
        Username = "zahid",
        Password = "password123",
        Balance = 50000,
        AccountNumber = "ACC001"
    },
    ["john"] = new User
    {
        Username = "john",
        Password = "pass456",
        Balance = 30000,
        AccountNumber = "ACC002"
    }
};

var sessions = new Dictionary<string, string>(); // sessionId -> username

// ============================================
// API ENDPOINTS
// ============================================

// 1. LOGIN - Creates a session
app.MapPost("/api/login", (LoginRequest request) =>
{
    Console.WriteLine($"[LOGIN] Attempt for user: {request.Username}");

    if (users.TryGetValue(request.Username, out var user) &&
        user.Password == request.Password)
    {
        // Create session
        var sessionId = Guid.NewGuid().ToString();
        sessions[sessionId] = request.Username;

        Console.WriteLine($"[LOGIN] Success! SessionId: {sessionId}");

        return Results.Ok(new LoginResponse
        {
            Success = true,
            Message = "Login successful",
            SessionId = sessionId,
            Username = user.Username
        });
    }

    Console.WriteLine("[LOGIN] Failed - Invalid credentials");
    return Results.Unauthorized();
});

// 2. GET BALANCE - Requires session
app.MapGet("/api/balance", (HttpContext context) =>
{
    // Extract session from Authorization header
    var authHeader = context.Request.Headers["Authorization"].ToString();
    Console.WriteLine($"[BALANCE] Auth header: {authHeader}");

    if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Session "))
    {
        Console.WriteLine("[BALANCE] No valid session");
        return Results.Unauthorized();
    }

    var sessionId = authHeader.Replace("Session ", "");

    if (sessions.TryGetValue(sessionId, out var username) &&
        users.TryGetValue(username, out var user))
    {
        Console.WriteLine($"[BALANCE] Success for {username}: {user.Balance}");

        return Results.Ok(new BalanceResponse
        {
            Balance = user.Balance,
            AccountNumber = user.AccountNumber,
            Username = user.Username
        });
    }

    Console.WriteLine("[BALANCE] Invalid session");
    return Results.Unauthorized();
});

// 3. TRANSFER MONEY - Requires session (This will trigger preflight!)
app.MapPost("/api/transfer", (TransferRequest request, HttpContext context) =>
{
    Console.WriteLine($"[TRANSFER] Request received");

    var authHeader = context.Request.Headers["Authorization"].ToString();

    if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Session "))
    {
        Console.WriteLine("[TRANSFER] No valid session");
        return Results.Unauthorized();
    }

    var sessionId = authHeader.Replace("Session ", "");

    if (!sessions.TryGetValue(sessionId, out var username) ||
        !users.TryGetValue(username, out var user))
    {
        Console.WriteLine("[TRANSFER] Invalid session");
        return Results.Unauthorized();
    }

    if (user.Balance < request.Amount)
    {
        Console.WriteLine($"[TRANSFER] Insufficient funds");
        return Results.BadRequest(new { error = "Insufficient funds" });
    }

    // Perform transfer
    user.Balance -= request.Amount;

    Console.WriteLine($"[TRANSFER] Success! {username} transferred {request.Amount}. New balance: {user.Balance}");

    return Results.Ok(new TransferResponse
    {
        Success = true,
        Message = $"Transferred {request.Amount:C} successfully",
        NewBalance = user.Balance,
        TransactionId = Guid.NewGuid().ToString()
    });
});

// 4. DELETE ACCOUNT - To demonstrate preflight with DELETE method
app.MapDelete("/api/account", (HttpContext context) =>
{
    Console.WriteLine($"[DELETE] Account deletion request");

    var authHeader = context.Request.Headers["Authorization"].ToString();

    if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Session "))
    {
        return Results.Unauthorized();
    }

    var sessionId = authHeader.Replace("Session ", "");

    if (sessions.TryGetValue(sessionId, out var username))
    {
        Console.WriteLine($"[DELETE] Account {username} would be deleted (simulation)");

        return Results.Ok(new
        {
            message = "Account deleted successfully (simulated)",
            username = username
        });
    }

    return Results.Unauthorized();
});

Console.WriteLine("🚀 Bank API running on http://localhost:5001");
Console.WriteLine("📝 Swagger UI: http://localhost:5001/swagger");
Console.WriteLine("\n👤 Test Users:");
Console.WriteLine("   Username: zahid, Password: password123, Balance: $50,000");
Console.WriteLine("   Username: john, Password: pass456, Balance: $30,000");

app.Run();

// ============================================
// DATA MODELS
// ============================================

record User
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public decimal Balance { get; set; }
    public string AccountNumber { get; set; } = "";
}

record LoginRequest(string Username, string Password);

record LoginResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public string SessionId { get; set; } = "";
    public string Username { get; set; } = "";
}

record BalanceResponse
{
    public decimal Balance { get; set; }
    public string AccountNumber { get; set; } = "";
    public string Username { get; set; } = "";
}

record TransferRequest
{
    public string ToAccount { get; set; } = "";
    public decimal Amount { get; set; }
}

record TransferResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public decimal NewBalance { get; set; }
    public string TransactionId { get; set; } = "";
}