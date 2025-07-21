using ModelAdmin.Infrastructure.Data.Context; // DbContext sınıfımızı kullanabilmek için
using Microsoft.EntityFrameworkCore;
using ModelAdmin.Application.Interfaces;
using ModelAdmin.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------
// 🛠️ 1. Temel servisleri kaydediyoruz
// ------------------------------------

// Controller desteği ekleniyor
builder.Services.AddControllers();

//  AutoMapper servisi
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

//  PostgreSQL bağlantısı için DbContext'i kaydediyoruz
builder.Services.AddDbContext<ApplicationDbContext>(opts =>
    opts.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

//  Swagger desteği (dokümantasyon ve test için)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//  Boyut servisi
builder.Services.AddScoped<IBoyutService, BoyutService>();

//  ✅ React frontend için CORS desteği tanımlanıyor
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173") // Vite frontend portu
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// ------------------------------------
//  2. HTTP pipeline yapılandırılıyor
// ------------------------------------

// (Sadece geliştirme ortamında) Swagger arayüzünü aktif et
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//  HTTPS yönlendirme (http istekleri https'e yönlendirilir)
app.UseHttpsRedirection();

//  ✅ CORS middleware aktif ediliyor
app.UseCors("AllowReactApp");

//  Controller'lara gelen istekleri yönlendiriyoruz
app.MapControllers();

//  Uygulama başlatılıyor
app.Run();
