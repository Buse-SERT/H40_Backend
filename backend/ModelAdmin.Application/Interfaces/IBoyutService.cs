// ModelAdmin.Api.Services/IBoyutService.cs
// -------------------------------------------------
// Bu arayüz (interface), BoyutService sınıfının gerçekleştireceği iş mantığı operasyonlarını
// tanımlar. Controller katmanı, bu interface üzerinden servise bağımlı hale gelir ve
// uygulamadaki Boyut iş kurallarının (business logic) soyutlanmasını sağlar.

using System.Collections.Generic;
using System.Threading.Tasks;
using ModelAdmin.Application.Dtos.Boyut;
using AutoMapper;
using ModelAdmin.Domain.Entities;
namespace ModelAdmin.Application.Interfaces;

/// <summary>
/// Boyutlar üzerinde yapılabilecek özel işlemleri tanımlar:
/// - Dil bazlı sorgulama
/// - Soft-deleted kayıtları listeleme
/// - Silinmiş kayıtları geri getirme (restore)
/// - Kalıcı silme (hard delete)
/// </summary>
public interface IBoyutService
{
    /// <summary>
    /// Belirtilen dil koduna/gösterimine sahip, aktif ve silinmemiş Boyut kayıtlarını getirir.
    /// </summary>
    /// <param name="dilAdi">Filtre uygulanacak dil adı ("Türkçe", "English" vb.).</param>
    /// <returns>BoyutDto listesi; eğer kayıt yoksa boş liste döner.</returns>
    Task<List<BoyutDto>> GetByLanguageAsync(string dilAdi);

    /// <summary>
    /// Sadece soft-delete edilmiş (SilindiMi == true) Boyut kayıtlarını listeler.
    /// </summary>
    /// <returns>Silinmiş BoyutDto listesi.</returns>
    Task<List<BoyutDto>> GetDeletedAsync();

    /// <summary>
    /// Soft-delete edilmiş bir Boyut kaydını geri kurtarır (SilindiMi false olarak günceller).
    /// </summary>
    /// <param name="id">Geri kurtarılacak BoyutId.</param>
    /// <returns>
    /// true: kayıt başarıyla kurtarıldı;
    /// false: kayıt bulunamadı veya zaten silinmemiş.
    /// </returns>
    Task<bool> RestoreAsync(int id);

    /// <summary>
    /// Soft-delete global filter varsa da göz ardı ederek, belirtilen Boyut kaydını
    /// veritabanından tamamen siler (hard delete).
    /// </summary>
    /// <param name="id">Kalıcı silinecek BoyutId.</param>
    /// <returns>
    /// true: silme başarılı;
    /// false: kayıt bulunamadı.
    /// </returns>
    Task<bool> HardDeleteAsync(int id);
}

