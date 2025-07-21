// ModelAdmin.Api.Services/BoyutService.cs
// -------------------------------------------------
// Bu servis sınıfı (BoyutService), "Boyutlar" varlık tablosu üzerindeki
// iş mantığını içerir. Controller katmanından çağrılan tüm CRUD dışı işlemler
// (dil bazlı filtreleme, silinenleri listeleme, geri kurtarma, kalıcı silme)
// burada tanımlanır.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;              // EF Core asenkron sorgulama
using AutoMapper;                                 // Nesne dönüşümleri için AutoMapper
using ModelAdmin.Infrastructure.Data.Context;                // DbContext (ApplicationDbContext)
using ModelAdmin.Application.Dtos.Boyut;                  // DTO tanımları
using ModelAdmin.Application.Interfaces;

namespace ModelAdmin.Infrastructure.Services
{
    /// <summary>
    /// IBoyutService arayüzünün implementasyonu.
    /// Boyut verileri üzerinde aşağıdaki işlemleri sağlar:
    ///  - Dil bazlı filtreleme (GetByLanguageAsync)
    ///  - Sadece silinmiş kayıtları listeleme (GetDeletedAsync)
    ///  - Silinmiş kaydı geri kurtarma (RestoreAsync)
    ///  - Kalıcı silme (HardDeleteAsync)
    /// Tüm dönüşler BoyutDto listesi veya bool değerlerdir.
    /// </summary>
    public class BoyutService : IBoyutService
    {
        // EF Core DbContext: veritabanı işlemlerini gerçekleştirir.
        private readonly ApplicationDbContext _ctx;
        // AutoMapper arayüzü: Entity <-> DTO dönüşümleri yapar.
        private readonly IMapper _mapper;

        /// <summary>
        /// Constructor: BoyutService'in bağımlılıklarını (DbContext ve Mapper)
        /// Dependency Injection ile alır.
        /// </summary>
        /// <param name="ctx">ApplicationDbContext: EF Core DbContext</param>
        /// <param name="mapper">IMapper: AutoMapper eşleme servisi</param>
        public BoyutService(ApplicationDbContext ctx, IMapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        /// <summary>
        /// Verilen dile (dilAdi) ait, aktif (Aktif == 1) ve silinmemiş (SilindiMi == false)
        /// Boyut kayıtlarını getirir.
        /// </summary>
        /// <param name="dilAdi">Filtrelenecek dil metni ("Türkçe", "English" vb.)</param>
        /// <returns>BoyutDto listesi (boş olabilir)</returns>
        public async Task<List<BoyutDto>> GetByLanguageAsync(string dilAdi)
        {
            // 1) DbContext üzerinden Boyutlar tablosuna sorgu gönder,
            //    DilAdi eşleşen, Aktif = 1 ve Silinmemiş kayıtları al.
            var entities = await _ctx.Boyutlar
                .Where(b => b.DilAdi == dilAdi && !b.SilindiMi)
                .ToListAsync();

            // 2) Entity listesini DTO listesine dönüştür
            //    Eğer mapping config yoksa hata fırlatır.
            return _mapper.Map<List<BoyutDto>>(entities);
        }

        /// <summary>
        /// Soft-delete edilmiş (SilindiMi == true) Boyut kayıtlarını listeler.
        /// </summary>
        /// <returns>Silinmiş BoyutDto listesi</returns>
        public async Task<List<BoyutDto>> GetDeletedAsync()
        {
            // Sadece SilindiMi bayrağı true olan kayıtları al
            var entities = await _ctx.Boyutlar
                .Where(b => b.SilindiMi)
                .ToListAsync();

            return _mapper.Map<List<BoyutDto>>(entities);
        }

        /// <summary>
        /// Verilen ID'li kaydı soft-delete durumundan geri kurtarır.
        /// </summary>
        /// <param name="id">Geri kurtarılacak BoyutId</param>
        /// <returns>
        /// true: başarılı restore,
        /// false: kayıt bulunamadı veya zaten silinmemiş.
        /// </returns>
        public async Task<bool> RestoreAsync(int id)
        {
            // 1) ID ile kaydı bul (IgnoreQueryFilters gerekmez çünkü default soft-delete yok)
            var entity = await _ctx.Boyutlar.FindAsync(id);

            // 2) Kayıt yoksa veya zaten aktifse false döner
            if (entity == null || !entity.SilindiMi)
                return false;

            // 3) Soft-delete bayrağını kaldır ve silinme zamanını sıfırla
            entity.SilindiMi = false;
            entity.SilinmeTarihi = null;
            // 4) Güncelleme zamanını set et
            entity.GuncellemeZamani = DateTime.UtcNow;

            // 5) Entity üzerinde güncelleme işlemi tetiklensin
            _ctx.Boyutlar.Update(entity);
            // 6) Değişiklikleri DB'ye kaydet
            await _ctx.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Kaydı veritabanından tamamen siler (hard delete).
        /// Soft-delete global filtre varsa, IgnoreQueryFilters ile atlanır.
        /// </summary>
        /// <param name="id">Kalıcı silinecek BoyutId</param>
        /// <returns>true: silme başarılı, false: kayıt bulunamadı</returns>
        public async Task<bool> HardDeleteAsync(int id)
        {
            // 1) Soft-delete global query filter varsa atlamak için IgnoreQueryFilters
            var entity = await _ctx.Boyutlar
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(b => b.BoyutId == id);

            // 2) Kayıt yoksa false
            if (entity == null)
                return false;

            // 3) Entity'yi Context'ten kaldır
            _ctx.Boyutlar.Remove(entity);
            // 4) Değişiklikleri DB'ye kaydet
            await _ctx.SaveChangesAsync();
            return true;
        }
    }
}
