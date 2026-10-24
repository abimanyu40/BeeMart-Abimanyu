using Backend.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(opt => opt.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=BeeMart.db";
builder.Services.AddDbContext<BeeMartDbContext>(opt =>
{
    if (conn.Contains(".db", StringComparison.OrdinalIgnoreCase))
        opt.UseSqlite(conn);
    else
        opt.UseSqlServer(conn);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BeeMartDbContext>();
    DataSeeder.Seed(db);
}

app.UseCors("AllowAll");
app.MapControllers();

app.Run();
