using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Register the user service as a singleton for in-memory storage
builder.Services.AddSingleton<IUserService, UserService>();

// Add OpenAPI/Swagger support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline (middleware order is critical!)
// 1. Error Handling Middleware - Must be first to catch all exceptions
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Authentication Middleware - Validate tokens before processing requests
app.UseApiKeyAuthentication();

// 3. Request Logging Middleware - Log requests after authentication
app.UseRequestLogging();

// Enable Swagger/OpenAPI in development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Add a health check endpoint (bypasses authentication)
app.MapGet("/health", () => Results.Ok(new 
{ 
    status = "Healthy", 
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
}))
.WithName("HealthCheck");

// Map controller routes
app.MapControllers();

// Log application startup
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("User Management API starting up...");
logger.LogInformation("API Key for authentication: {ApiKey}", 
    builder.Configuration["ApiKey"] ?? "techhive-secret-api-key-2024");

app.Run();