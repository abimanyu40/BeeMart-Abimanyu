using System;
using Backend.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "BeeMart POS API",
        Version = "v1",
        Description = "Backend RESTful API for BeeMart Point of Sale System"
    });
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configure Database
var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
var sqliteConn = builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=BeeMart.db";
var dbProvider = builder.Configuration["DatabaseProvider"] ?? "SqlServer";

builder.Services.AddDbContext<BeeMartDbContext>(options =>
{
    bool configured = false;
    if (dbProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        try
        {
            // Test if SQL Server is responsive with a quick timeout
            var testBuilder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connStr)
            {
                ConnectTimeout = 2
            };
            using var testConn = new Microsoft.Data.SqlClient.SqlConnection(testBuilder.ConnectionString);
            testConn.Open();
            options.UseSqlServer(connStr);
            configured = true;
        }
        catch
        {
            // Fall back to SQLite if SQL Server is not running on machine
            Console.WriteLine("[INFO] SQL Server is not accessible. Falling back to SQLite for local execution.");
            options.UseSqlite(sqliteConn);
            configured = true;
        }
    }

    if (!configured)
    {
        options.UseSqlite(sqliteConn);
    }
});

var app = builder.Build();

// Auto-migrate and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<BeeMartDbContext>();
        DataSeeder.Seed(context);
        logger.LogInformation("Database initialized and seeded successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while initializing the database.");
    }
}

if (args.Contains("--test"))
{
    await Backend.VerificationTests.RunAsync(app.Services);
    return;
}

// Configure HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "BeeMart POS API v1");
});

app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

app.Run();
