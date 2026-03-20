using UserApi.Middleware;
using UserApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSingleton<UserStore>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

// Register the custom API Key authentication middleware
app.UseMiddleware<ApiKeyAuthMiddleware>();

app.MapControllers();

app.Run();
