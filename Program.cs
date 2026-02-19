using ModelContextProtocol.Server;

var builder = WebApplication.CreateBuilder(args);

// Add MCP services
builder.Services
    .AddMcpServer()
    .WithHttpTransport()  
    .WithToolsFromAssembly();

var app = builder.Build();

app.MapMcp();

app.Run("http://localhost:5000");
