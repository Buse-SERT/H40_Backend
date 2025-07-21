// ModelAdmin.Api.Controllers/BoyutlarController.cs
// ---------------------------------------------------
// Bu controller sınıfı, "Boyutlar" varlıkları üzerinde RESTful CRUD işlemlerini
// ve ek fonksiyonları (soft-delete, hard-delete, restore, dil bazlı filtreleme) sunar.
// - Boyutlar veritabanı tablosunun API katmanındaki giriş/çıkış noktasıdır.
// - Entity (ModelAdmin.Api.Data.Entities.Boyutlar) ile DTO (ModelAdmin.Api.Dtos.Boyut.BoyutDto)
//   dönüşümlerini AutoMapper (IMapper) ile gerçekleştirir.
// - Diller bazlı sorgulamayı servis katmanından (IBoyutService) alır.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;                  // ApiController, ActionResult<> gibi temel MVC/API attribute ve sınıflarını içerir.
using Microsoft.EntityFrameworkCore;               // EF Core ile veritabanı sorgulaması için gereken metodları (.ToListAsync, .FindAsync vs.) barındırır.
using AutoMapper;                                  // IMapper arayüzü ile DTO ve Entity arasında otomatik dönüşüm yapmak için kullanılır.
using ModelAdmin.Infrastructure.Data.Context;             // ApplicationDbContext (DbContext) sınıfına erişim için. Veritabanı ile konuşan ana bileşendir.
using ModelAdmin.Domain.Entities;                // Boyutlar veritabanı varlık (entity) sınıfına erişim için. Tablonun C# karşılığıdır.
using ModelAdmin.Application.Dtos.Boyut;                   // BoyutDto, BoyutCreateDto, BoyutUpdateDto gibi Veri Taşıma Nesneleri'ne (DTO) erişim için.
using ModelAdmin.Application.Interfaces;                     // IBoyutService arayüzü, iş mantığını controller'dan soyutlamak için kullanılır.

namespace ModelAdmin.Api.Controllers;

/// <summary>
/// "api/Boyutlar" route'u altında Boyut ile ilgili tüm HTTP isteklerini karşılar.
/// CRUD işlemleri ve ek olarak soft-delete, restore, hard-delete, dil bazlı filtre sağlar.
/// </summary>
[Route("api/[controller]")] // URL'in "api/Boyutlar" olmasını sağlar. [controller] kısmı, sınıf adından "Controller" kelimesi atılarak otomatik olarak "Boyutlar" ile değiştirilir.
[ApiController]             // Bu attribute, API controller'ları için standart davranışları (örn: otomatik model doğrulama, [FromBody] varsayımı) etkinleştirir.
public class BoyutlarController : ControllerBase
{
    // Dependency Injection (Bağımlılık Enjeksiyonu) ile alınan servisler.
    // Bu servislerin "ömrü" (lifetime) Program.cs (veya Startup.cs) dosyasında yönetilir.
    // 'readonly' anahtar kelimesi, bu değişkenlerin sadece constructor içinde atanabileceğini garantiler.
    private readonly ApplicationDbContext _ctx;      // Veritabanı işlemleri için kullanılır. EF Core'un DbContext sınıfıdır.
    private readonly IMapper _mapper;             // Entity <-> DTO dönüşümleri için kullanılır. AutoMapper kütüphanesinden gelir.
    private readonly IBoyutService _boyutService; // Daha karmaşık veya birden fazla controller'da kullanılacak iş mantığı için oluşturulan servis katmanıdır.

    /// <summary>
    /// Constructor: ASP.NET Core'un Dependency Injection mekanizması bu constructor'ı çağırır
    /// ve parametre olarak istediğimiz servislerin (Scoped, Transient veya Singleton) birer örneğini (instance) otomatik olarak oluşturup bize verir.
    /// </summary>
    public BoyutlarController(
        ApplicationDbContext ctx,
        IMapper mapper,
        IBoyutService boyutService)
    {
        _ctx = ctx;
        _mapper = mapper;
        _boyutService = boyutService;
    }

    /// <summary>
    /// HTTP GET isteği ile 'api/Boyutlar' adresine gelen istekleri karşılar.
    /// Aktif (yani SilindiMi bayrağı 'false' olan) tüm boyutları listeler.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BoyutDto>>> GetBoyutlar()
    {
        // Veritabanına bağlanır (_ctx), Boyutlar tablosuna gider (.Boyutlar)
        // ve 'SilindiMi' kolonu 'false' olan tüm kayıtları filtreler (.Where).
        // 'async' ve 'await' kullanımı, veritabanı sorgusu tamamlanana kadar sunucunun diğer isteklere cevap verebilmesini sağlar (non-blocking I/O).
        // .ToListAsync() metodu, oluşturulan sorguyu veritabanında çalıştırır ve sonuçları bir liste olarak alır.
        var boyutEntityListesi = await _ctx.Boyutlar
                                    .Where(b => !b.SilindiMi)
                                    .ToListAsync();

        // Veritabanından gelen 'Boyutlar' entity listesini, API consumer'a (örn: frontend) göndermek için 'BoyutDto' listesine dönüştürürüz.
        // Bu dönüşüm, veritabanı yapısını dış dünyadan gizler ve sadece gerekli alanları göndermemizi sağlar.
        // _mapper.Map<HedefTip>(kaynakVeri) şeklinde çalışır.
        var boyutDtoListesi = _mapper.Map<List<BoyutDto>>(boyutEntityListesi);

        // 'Ok()' metodu, HTTP 200 (Başarılı) durum kodu ile birlikte DTO listesini JSON formatında döndürür.
        return Ok(boyutDtoListesi);
    }

    /// <summary>
    /// HTTP GET isteği ile 'api/Boyutlar/{id}' (örn: api/Boyutlar/5) adresine gelen istekleri karşılar.
    /// Belirtilen ID'ye sahip ve aktif olan tek bir boyutu getirir.
    /// </summary>
    [HttpGet("{id}")] // Route'a ek olarak bir parametre ({id}) alacağını belirtir.
    public async Task<ActionResult<BoyutDto>> GetBoyut(int id)
    {
        // .FirstOrDefaultAsync metodu, koşula uyan ilk kaydı bulur. Eğer kayıt bulamazsa 'null' döner.
        // Burada hem ID'nin eşleşmesi hem de kaydın silinmemiş olması koşulu aranır.
        var boyutEntity = await _ctx.Boyutlar
                                .FirstOrDefaultAsync(b => b.BoyutId == id && !b.SilindiMi);

        // Eğer veritabanından 'null' sonuç döndüyse, bu ID'ye sahip bir boyut yok demektir.
        // 'NotFound()' metodu, standart bir HTTP 404 (Bulunamadı) yanıtı oluşturur. Bu, REST API'ler için doğru bir yaklaşımdır.
        if (boyutEntity == null)
        {
            return NotFound("Belirtilen ID'ye sahip aktif bir boyut bulunamadı.");
        }
        
        // Bulunan 'Boyutlar' entity'sini 'BoyutDto'ya dönüştürür.
        var boyutDto = _mapper.Map<BoyutDto>(boyutEntity);

        // 'Ok()' ile HTTP 200 ve bulunan kaydın DTO'sunu döndürür.
        return Ok(boyutDto);
    }

    /// <summary>
    /// HTTP POST isteği ile 'api/Boyutlar' adresine gelen istekleri karşılar.
    /// Request'in body kısmında gönderilen JSON verisini kullanarak yeni bir boyut oluşturur.
    /// </summary>
    [HttpPost]
    // [ApiController] attribute'u sayesinde, ASP.NET Core gelen JSON'u otomatik olarak BoyutCreateDto nesnesine dönüştürmeye çalışır ([FromBody] varsayımı).
    public async Task<ActionResult<BoyutDto>> PostBoyut(BoyutCreateDto dto)
    {
        // Gelen 'BoyutCreateDto' nesnesini, veritabanına kaydedilecek olan 'Boyutlar' entity nesnesine dönüştürüyoruz.
        // Bu sayede, client'ın sadece oluşturma için gerekli alanları göndermesini sağlarız (örn: ID veya oluşturma tarihi göndermez).
        var yeniBoyutEntity = _mapper.Map<Boyutlar>(dto);
        
        // Hazırlanan yeni entity'yi EF Core'un takip mekanizmasına "eklenmek üzere" işaretliyoruz.
        // Bu aşamada henüz veritabanına HİÇBİR sorgu gitmez.
        _ctx.Boyutlar.Add(yeniBoyutEntity);

        // .SaveChangesAsync() çağrıldığında, EF Core takip ettiği tüm değişiklikleri (bu durumda tek bir 'Add' işlemi)
        // tek bir transaction içinde veritabanına gönderir. 'INSERT INTO Boyutlar...' sorgusu burada çalışır.
        // 'await' ile bu işlemin bitmesini bekleriz.
        await _ctx.SaveChangesAsync();
        
        // SaveChangesAsync'ten sonra, veritabanı tarafından otomatik olarak oluşturulan 'BoyutId' ve diğer default değerler
        // 'yeniBoyutEntity' nesnesine EF Core tarafından otomatik olarak doldurulur.

        // Şimdi, oluşturulmuş ve ID'si belli olan entity'yi client'a geri döndürmek için tekrar DTO'ya çeviriyoruz.
        var resultDto = _mapper.Map<BoyutDto>(yeniBoyutEntity);

        // 'CreatedAtAction' metodu, REST standartlarına uygun bir HTTP 201 (Oluşturuldu) yanıtı döndürür.
        // Bu yanıtın 'Location' başlığında, yeni oluşturulan kaynağa nasıl erişileceğinin URL'i bulunur (örn: /api/Boyutlar/123).
        // 1. parametre: Hangi action'ın URL'inin oluşturulacağı (bu durumda 'GetBoyut' metodu).
        // 2. parametre: O action'ın route parametreleri (new { id = resultDto.BoyutId }).
        // 3. parametre: Response body'sinde gidecek olan veri (oluşturulan nesnenin DTO'su).
        return CreatedAtAction(nameof(GetBoyut), new { id = resultDto.BoyutId }, resultDto);
    }

    /// <summary>
    /// HTTP PUT isteği ile 'api/Boyutlar/{id}' adresine gelen istekleri karşılar.
    /// Mevcut bir boyutu, request body'sinde gönderilen verilerle günceller.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBoyut(int id, BoyutUpdateDto dto)
    {
        // '.FindAsync(id)' metodu, verilen primary key'e sahip kaydı bulmak için optimize edilmiş bir yoldur.
        // Önce memory'deki (cache) değişikliklere bakar, bulamazsa veritabanına gider.
        var existingEntity = await _ctx.Boyutlar.FindAsync(id);

        // Güncellenecek kayıt bulunamazsa veya "silinmiş" olarak işaretlenmişse, işlem yapılamaz.
        // Bu durumda 404 Not Found döndürmek mantıklıdır.
        if (existingEntity == null || existingEntity.SilindiMi)
        {
            return NotFound("Güncellenecek kayıt bulunamadı veya silinmiş.");
        }

        // AutoMapper'ın bu kullanımı, 'dto' içindeki verileri 'existingEntity' üzerine yazar.
        // `_mapper.Map<Boyutlar>(dto)` gibi yeni bir nesne oluşturmak yerine,
        // EF Core'un zaten takip ettiği mevcut entity'yi günceller. Bu, 'UPDATE' sorgusu için gereklidir.
        _mapper.Map(dto, existingEntity);
        
        // EF Core, 'existingEntity' nesnesinin değiştirildiğini anlar ve SaveChangesAsync çağrıldığında
        // bir 'UPDATE Boyutlar SET ... WHERE BoyutId = ...' sorgusu oluşturup çalıştırır.
        await _ctx.SaveChangesAsync();

        // Başarılı bir PUT veya DELETE işleminden sonra, genellikle bir içerik döndürülmez.
        // 'NoContent()' metodu, HTTP 204 (İçerik Yok) durum kodunu döndürür. Bu, "işlemin başarılı oldu, ama sana geri döndürecek bir içeriğim yok" anlamına gelir.
        return NoContent();
    }

    /// <summary>
    /// HTTP DELETE isteği ile 'api/Boyutlar/{id}/soft' adresine gelen istekleri karşılar.
    //  Kaydı veritabanından FİZİKSEL olarak silmez, sadece 'SilindiMi' bayrağını 'true' olarak günceller (Soft-delete).
    /// </summary>
    [HttpDelete("{id}/soft")]
    public async Task<IActionResult> DeleteBoyut(int id)
    {
        // Önce silinecek kaydın var olup olmadığını kontrol ediyoruz.
        var entity = await _ctx.Boyutlar.FindAsync(id);
        if (entity == null || entity.SilindiMi)
        {
            // Kayıt yoksa veya zaten silinmişse, tekrar silmeye gerek yok. 404 döndürüyoruz.
            return NotFound("Silinecek kayıt bulunamadı veya zaten silinmiş.");
        }
        
        // Soft-delete işlemini gerçekleştiriyoruz.
        entity.SilindiMi = true;
        entity.SilinmeTarihi = DateTime.UtcNow; // Silinme zamanını UTC (evrensel saat) olarak kaydetmek sunucu uygulamaları için en iyi pratiktir.

        // Değişikliği veritabanına yansıtmak için SaveChangesAsync'i çağırıyoruz.
        // EF Core bu entity'nin 'SilindiMi' ve 'SilinmeTarihi' alanlarının değiştiğini fark edip bir UPDATE sorgusu çalıştıracaktır.
        await _ctx.SaveChangesAsync();
        
        // İşlem başarılı olduğu için HTTP 204 NoContent döndürüyoruz.
        return NoContent();
    }

    // --- Servis Katmanı Kullanan Metotlar ---
    // Aşağıdaki metotlarda iş mantığı doğrudan controller içinde değil, _boyutService içinde yer alır.
    // Bu, kod tekrarını önler ve "separation of concerns" (sorumlulukların ayrılması) prensibine uyar.
    // Controller sadece HTTP isteklerini almak ve yanıtları formatlamakla ilgilenir.

    /// <summary>
    /// GET 'api/Boyutlar/by-language?dilAdi=...'
    /// Query string ile belirtilen dile göre aktif boyutları döner. İş mantığı servis katmanındadır.
    /// </summary>
    [HttpGet("by-language")]
    public async Task<ActionResult<List<BoyutDto>>> GetByLanguage([FromQuery] string dilAdi = "Türkçe")
    {
        // Controller, işin nasıl yapılacağını bilmez. Sadece ilgili servisi çağırır.
        var list = await _boyutService.GetByLanguageAsync(dilAdi);
        
        if (!list.Any()) // .Any(), listenin boş olup olmadığını kontrol etmenin en performanslı yoludur.
        {
            return NotFound($"\"{dilAdi}\" dilinde kayıt bulunamadı.");
        }

        return Ok(list);
    }

    /// <summary>
    /// GET 'api/Boyutlar/deleted'
    /// Sadece soft-delete edilmiş (çöp kutusundaki) kayıtları listeler.
    /// </summary>
    [HttpGet("deleted")]
    public async Task<ActionResult<List<BoyutDto>>> GetDeletedBoyutlar()
    {
        var list = await _boyutService.GetDeletedAsync();
        if (!list.Any())
        {
            return NotFound("Silinmiş kayıt bulunamadı.");
        }
        return Ok(list);
    }

    /// <summary>
    /// POST 'api/Boyutlar/{id}/restore'
    /// Soft-delete edilmiş bir kaydı geri getirir (SilindiMi = false yapar).
    /// </summary>
    [HttpPost("{id}/restore")]
    public async Task<IActionResult> RestoreBoyut(int id)
    {
        // Servis metodu, işlemin başarılı olup olmadığını bir boolean ile dönebilir.
        var basariliMi = await _boyutService.RestoreAsync(id);
        if (!basariliMi)
        {
            return NotFound($"ID={id} olan kayıt bulunamadı veya zaten aktif durumda.");
        }
        
        return NoContent();
    }

    /// <summary>
    /// DELETE 'api/Boyutlar/{id}/hard'
    /// Kaydı veritabanından tamamen (fiziksel olarak) siler. DİKKATLİ KULLANILMALIDIR.
    /// </summary>
    [HttpDelete("{id}/hard")]
    public async Task<IActionResult> HardDeleteBoyut(int id)
    {
        var basariliMi = await _boyutService.HardDeleteAsync(id);
        if (!basariliMi)
        {
            return NotFound($"ID={id} olan kayıt bulunamadı.");
        }

        return NoContent();
    }
}
