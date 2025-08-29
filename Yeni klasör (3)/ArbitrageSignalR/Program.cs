using ArbitrageSignalR.Hubs;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR;
using AutoMapper;
using ArbitrageSignalR.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Controller servisi kaldırıldı (geçici testler bitti)

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// SignalR servisini ekle + JSON serializer camelCase için ayarla
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
}).AddJsonProtocol(options =>
{
    options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

// CORS yapılandırması
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5500",     // Frontend çalıştığın port (Live Server ise genelde bu)
                "https://localhost:44322",   // Swagger veya başka frontend varsa
                "https://localhost:7252"     // Backend kendisi
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials(); // SignalR için gerekli
    });
});

var app = builder.Build();

// Geliştirme ortamı için özel sayfa
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Routing ve CORS middleware'lerini sırayla yerleştir
app.UseRouting();
app.UseCors("CorsPolicy");

// Hub endpoint'lerini ekle
app.MapHub<AppHub>("/appHub");

app.Run();
