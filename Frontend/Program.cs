using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// 1. Daftarkan Razor Pages & In-Memory Session
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(opt => {
    opt.IdleTimeout = TimeSpan.FromMinutes(60);
    opt.Cookie.HttpOnly = true;
    opt.Cookie.IsEssential = true;
});

// 2. Daftarkan HttpClient untuk memanggil Backend REST API (:5000)
builder.Services.AddHttpClient("BackendApi", client => {
    client.BaseAddress = new Uri(builder.Configuration["BackendApiUrl"] ?? "http://localhost:5000");
});
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// 3. Pipeline Middleware
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapRazorPages();

app.Run();
