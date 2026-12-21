namespace UserManagementApi.Middleware;

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _expectedToken;

    public TokenAuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _expectedToken = configuration["Authentication:ApiToken"] ?? "dev-secret-token-2025";
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only protect /api/* routes so /health and /swagger remain accessible
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        var authHeader = context.Request.Headers.Authorization.ToString();
        if (authHeader != $"Bearer {_expectedToken}")
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. Provide a valid Bearer token." });
            return;
        }

        await _next(context);
    }
}
