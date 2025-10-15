using Microsoft.Extensions.Caching.Memory;
using SimpleMemoryCacheDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Register MemoryCache and Service
builder.Services.AddMemoryCache();
builder.Services.AddScoped<UserService>();

// Add Swagger (optional but helpful)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoint 1: Get all users (cached)
app.MapGet("/users", (UserService service) =>
{
    var users = service.GetUsers();
    return Results.Ok(users);
})
.WithName("GetUsers");


// Endpoint 2: Clear cache manually
app.MapGet("/users/clear-cache", (UserService service) =>
{
    service.ClearCache();
    return Results.Ok("Cache cleared successfully.");
})
.WithName("ClearCache");


app.Run();
