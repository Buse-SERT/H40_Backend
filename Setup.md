# Proje Kurulumu

## Veritabanı Kurulumu ve Dosyaları 

## 1 09_test.sql dosyasını pgadmin uzerinde calıstırınız


# Backend Kurulum Rehberi (.NET 8 Web API + PostgreSQL + EF Core)

Bu rehber, ModelAdmin projesi için .NET Web API altyapısını sıfırdan kurmak üzere hazırlanmıştır.

---

## 1 Solution Dosyası Oluşturma

Ana çözüm (solution) dosyasını oluşturuyoruz:


dotnet new sln -n ModelAdmin


## 2 Ana Web API projesini oluşturuyoruz:

dotnet new webapi -n ModelAdmin.Api

## 3 Web API projesini çözüm dosyasına bağlıyoruz

dotnet sln add ModelAdmin.Api/ModelAdmin.Api.csproj

## 4 Proje dizinine giriyoruz ve EF Core + PostgreSQL paketlerini ekliyoruz:

cd ModelAdmin.Api

dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Tools

## PostgreSQL'deki mevcut tablo yapılarından DbContext ve entity sınıflarını oluşturuyoruz:

dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=modeladmin;Username=postgres;Password=postgres" Npgsql.EntityFrameworkCore.PostgreSQL --output-dir Data/Entities --context-dir Data/Context --context ModelAdminContext --schema public --data-annotations --use-database-names --force


## 5 DbContext’i Program.cs’e Kaydet

`ModelAdminContext` sınıfını dependency injection (bağımlılık enjeksiyonu) sistemine tanıtmak için `Program.cs` dosyasına aşağıdaki satırı ekleyin:


builder.Services.AddDbContext<ModelAdminContext>(opts =>
    opts.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

## 6 Code Generation Tool Kurulumu

dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design

dotnet tool install --global dotnet-aspnet-codegenerator

dotnet tool update --global dotnet-aspnet-codegenerator



## 7 Scaffold Edilmiş Controller Oluşturma

Aşağıdaki komutla `Diller` tablosu için bir CRUD controller (`DillerController.cs`) oluşturacaksın:


dotnet aspnet-codegenerator controller \
  --name DillerController \
  --api \
  -m diller \
  -dc ModelAdminContext \
  --outDir Controllers

Parametreler:
-m diller → Entity ismin (diller.cs)
-dc ModelAdminContext → DbContext sınıfın
--outDir Controllers → Controller’ı Controllers klasörüne at

Bu komut çalıştıktan sonra:
Controllers/DillerController.cs dosyası oluşacak
Swagger’da otomatik endpoint'ler gözükecek (örneğin: GET /api/Diller, POST /api/Diller, vs.)


Aynı Komutu Diğer Tablolar İçin de Uygula
dotnet aspnet-codegenerator controller -name DillerController -api -m diller -dc ModelAdminContext --outDir Controllers
dotnet aspnet-codegenerator controller -name UlkelerController -api -m ulkeler -dc ModelAdminContext --outDir Controllers
dotnet aspnet-codegenerator controller -name SehirlerController -api -m sehirler -dc ModelAdminContext --outDir Controllers
dotnet aspnet-codegenerator controller -name UlkeDilController -api -m ulke_dil -dc ModelAdminContext --outDir Controllers

! Burada hata alırsak bazen swagger sqlserver nuget i istiyor

dotnet add package Microsoft.EntityFrameworkCore.SqlServer


dotnet aspnet-codegenerator controller -name DillerController -api -m diller -dc ModelAdminContext
dotnet aspnet-codegenerator controller -name UlkelerController -api -m ulkeler -dc ModelAdminContext
dotnet aspnet-codegenerator controller -name SehirlerController -api -m sehirler -dc ModelAdminContext
dotnet aspnet-codegenerator controller -name UlkeDilController -api -m ulke_dil -dc ModelAdminContext


## 8 Swagger test verisi

