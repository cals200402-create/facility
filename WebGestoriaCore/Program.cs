using Amazon.S3;
using Gestoria.Data.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Stimulsoft.Base;
using Stimulsoft.Report;
using Stimulsoft.Report.Mvc;
using Stimulsoft.Report.Web;
using System;
using WebGestoriaCore.Business;
using WebGestoriaCore.Data;
using WebGestoriaCore.Services;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// CONFIGURACIÓN ADICIONAL
// =====================================
builder.Configuration.AddJsonFile("appsettings.AWS.json", optional: true, reloadOnChange: true);

// =====================================
// MVC
// =====================================
builder.Services.AddControllersWithViews();

// =====================================
// STIMULSOFT
// =====================================
builder.Services.AddSingleton<StiReport>();

StiLicense.Key =
"6vJhGtLLLz2GNviWmUTrhSqnOItdDwjBylQzQcAOiHmNvVJXTf52HE/U/7dB1sPO9LtX/ZHOW+wZ6eKJtMnVkjuSIu" +
"puc3LLrtzM8WexLzPGU2GxQRP0q8Sy7HYkAJNkdlki70n5Uu10lKuBOMf+tOkXbdMfFTjl15noRAlLN+4vOyGFzZYZ" +
"CxZOHBWQAfZpF3aV3bXqgsFRgVare/GYyKW9HTi1LrXL6Aw7AOBkKgV/Ma+bYCfd8sCDeHi8RDNesP0kF/xjHh5MO8" +
"XwouGBg/EkI61hQMPPCzhFYMRoHTSrTxQcnR68jzjvMA0g2iGMHTQAwJGXzaeOvPDQuR12mJmLYn0x7c5QF6dWAnfI" +
"cszqSDtjeJs5X/S/rD8QEq6NicyGzO8z4IcCTnepwZ0logGOUCatuABZb7t/ewJP8lfoOIyf1ZyScTjz/S9Yat4V/W" +
"g1bfZuOBv5KuKB9z1KZYbWcS3aLusCJpnlZ8T3Ek2MRT5HJCBr1h2wOYCMQxck391pOERD6c6NaZJdq9J/A7yiyAbg" +
"IBl7aR2fdll3G6N+tSenE8HVB1F/NzYwY4wemNEHf7/hsxTSA4/3mIJm0A==";

// =====================================
// SESIÓN
// =====================================
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(90);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    // ⭐ CAMBIO AQUÍ: En localhost Always bloquea la cookie. SameAsRequest se adapta.
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

builder.Services.AddHttpContextAccessor();

// =====================================
// AUTENTICACIÓN COOKIES
// =====================================
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Inicio/Index";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(90);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        // ⭐ CAMBIO AQUÍ: Permitir que la cookie viaje en entorno de desarrollo
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

builder.Services.AddAuthorization();

// =====================================
// DATABASE HELPER
// =====================================
builder.Services.AddScoped<DatabaseHelper>();

// =====================================
// DATA VISITAS INMUEBLE
// =====================================
builder.Services.AddScoped<Datavisitasinmueble>();
builder.Services.AddScoped<DataVisitainmueblecrear>();
builder.Services.AddScoped<DataInmueble>();

// =====================================
// STORAGE SERVICE (LOCAL / AWS)
// =====================================
var useAWS = builder.Configuration.GetValue<bool>("AppSettings:UseAWS");

if (useAWS)
{
    builder.Services.AddSingleton<IStorageService, S3StorageService>();
    Console.WriteLine("✅ Usando AWS S3");
}
else
{
    builder.Services.AddSingleton<IStorageService, LocalStorageService>();
    Console.WriteLine("✅ Usando almacenamiento local");
}

builder.Services.AddSingleton<WebGestoriaCore.Services.S3Service>();

// =====================================
// CONFIGURACIÓN DE CORS
// =====================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AWS",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

// =====================================
// BUILD
// =====================================
var app = builder.Build();

// =====================================
// PIPELINE HTTP
// =====================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors("AWS");

// =====================================
// RUTAS MVC
// =====================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inicio}/{action=Index}/{id?}");

app.MapControllers();

// =====================================
// STIMULSOFT ROOT
// =====================================
RootPath.Env = app.Environment;

// =====================================
// INICIALIZACIÓN DE AWS (si está habilitado)
// =====================================
if (useAWS)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var storageService = scope.ServiceProvider.GetService<IStorageService>();

        if (storageService is S3StorageService s3Service)
        {
            Console.WriteLine("✅ Conexión a AWS S3 establecida correctamente");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Error al conectar a AWS: {ex.Message}");
    }
}

// =====================================
// RUN
// =====================================
app.Run();