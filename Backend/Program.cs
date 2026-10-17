using System;
using System.Linq;
using Backend.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// 1. Daftarkan Service API, Swagger & CORS
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(opt => opt.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// 2. Konfigurasi Database (Gunakan SQLite bawaan BeeMart.db agar langsung jalan)
var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=BeeMart.db";
builder.Services.AddDbContext<BeeMartDbContext>(opt =>
{
    if (conn.Contains(".db", StringComparison.OrdinalIgnoreCase))
        opt.UseSqlite(conn);
    else
        opt.UseSqlServer(conn);
});

var app = builder.Build();

// 3. Inisialisasi Database & Seeder Data Awal
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BeeMartDbContext>();
    DataSeeder.Seed(db);
}

// 4. Jalankan Otomasi Pengujian Kriteria Ujian jika ada argumen --test
if (args.Contains("--test"))
{
    await Backend.VerificationTests.RunAsync(app.Services);
    return;
}

// 5. Middleware Pipeline
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.MapControllers();

app.Run();
