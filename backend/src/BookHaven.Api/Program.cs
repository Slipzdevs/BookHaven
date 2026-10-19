using BookHaven.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionString = serviceProvider
        .GetRequiredService<IConfiguration>()
        .GetConnectionString("BookHavenDb")
        ?? throw new InvalidOperationException(
            "Connection string 'BookHavenDb' is not configured. Set it with dotnet user-secrets.");

    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 4, 0)));
});

var app = builder.Build();

app.UseExceptionHandler();

app.MapControllers();

app.Run();

public partial class Program { }
