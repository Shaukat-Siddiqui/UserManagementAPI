using System.Text.Json;

namespace UserManagementAPI.Middleware;

/// <summary>
/// Middleware for validating API tokens from incoming requests.
/// </summary>
public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;
    private const string ApiKeyHeaderName = "X-API-Key";
    private readonly string _validApiKey;

    public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger, IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _validApiKey = configuration["ApiKey"] ?? "techhive-secret-api-key-2024";
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for health check and OpenAPI endpoints
        if (context.Request.Path.StartsWithSegments("/health") ||
            context.Request.Path.StartsWithSegments("/openapi"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var providedApiKey))
        {
            _logger.LogWarning("Request missing API key. Path: {Path}, Method: {Method}", 
                context.Request.Path, context.Request.Method);
            
            await WriteUnauthorizedResponse(context, "Missing API key. Please provide a valid X-API-Key header.");
            return;
        }

        if (string.IsNullOrEmpty(providedApiKey) || providedApiKey != _validApiKey)
        {
            _logger.LogWarning("Invalid API key attempted. Path: {Path}, Method: {Method}", 
                context.Request.Path, context.Request.Method);
            
            await WriteUnauthorizedResponse(context, "Invalid API key. Access denied.");
            return;
        }

        _logger.LogDebug("Request authenticated successfully. Path: {Path}, Method: {Method}", 
            context.Request.Path, context.Request.Method);

        await _next(context);
    }

    private static async Task WriteUnauthorizedResponse(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";

        var response = new
        {
            error = "Unauthorized",
            message = message,
            timestamp = DateTime.UtcNow
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(response, options);
        await context.Response.WriteAsync(json);
    }
}

/// <summary>
/// Extension methods for authentication middleware.
/// </summary>
public static class AuthenticationMiddlewareExtensions
{
    /// <summary>
    /// Adds the authentication middleware to the application pipeline.
    /// </summary>
    public static IApplicationBuilder UseApiKeyAuthentication(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<AuthenticationMiddleware>();
    }
}