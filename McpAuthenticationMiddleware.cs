using System.Security.Claims;

public class McpAuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public McpAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.User.Identity?.IsAuthenticated ?? true)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        // Check if this is an MCP request
        if (context.Request.Path.StartsWithSegments("/mcp") || context.Request.Path == "/")
        {
            // Set correct content type for MCP if not present
            if (string.IsNullOrEmpty(context.Request.ContentType))
            {
                context.Request.ContentType = "application/json";
            }

            context.Request.EnableBuffering();

            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);

            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            // Debug logging
            Console.WriteLine($"Request body: {body}");
            Console.WriteLine($"Content-Type: {context.Request.ContentType}");
            Console.WriteLine($"Path: {context.Request.Path}");
            Console.WriteLine($"User authenticated: {context.User.Identity?.IsAuthenticated}");

            var allClaims = context.User.Claims.Select(c => $"{c.Type}: {c.Value}").ToList();
            Console.WriteLine($"User claims: {string.Join(", ", allClaims)}");

            if (body.Contains("\"method\":\"tools/call\""))
            {
                try
                {
                    var toolName = System
                        .Text.Json.JsonDocument.Parse(body)
                        .RootElement.GetProperty("params")
                        .GetProperty("name")
                        .GetString();

                    Console.WriteLine($"Tool requested: {toolName}");

                    var allowedTools = context
                        .User.Claims.Where(c => c.Type == "ToolAccess")
                        .Select(c => c.Value)
                        .ToList();

                    Console.WriteLine($"Allowed tools: {string.Join(", ", allowedTools)}");

                    if (!allowedTools.Contains(toolName ?? string.Empty))
                    {
                        Console.WriteLine($"Access denied for tool: {toolName}");
                        context.Response.StatusCode = 403;
                        await context.Response.WriteAsync("Forbidden - No access to this tool");
                        return;
                    }

                    Console.WriteLine($"Access granted for tool: {toolName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing tool request: {ex.Message}");
                    context.Response.StatusCode = 400;
                    await context.Response.WriteAsync($"Bad request: {ex.Message}");
                    return;
                }
            }
        }

        await _next(context);
    }
}

public static class McpAuthenticationMiddlewareExtensions
{
    public static IApplicationBuilder UseMcpAuthentication(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<McpAuthenticationMiddleware>();
    }
}
