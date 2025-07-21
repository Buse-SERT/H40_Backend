// ModelAdmin.Api.Dtos.Boyut/BoyutDto.cs
// -------------------------------------------------
// Bu DTO (Data Transfer Object), Boyutlar varlık sınıfının API üzerinden istemciye dönülecek
// versiyonunu temsil eder. Veri alışverişi sırasında gereksiz detayları gizleyip yalnızca
// gerekli alanları taşımak için kullanılır.

using System;
using System.Collections.Generic;

namespace ModelAdmin.Application.Dtos.Boyut;

/// <summary>
/// Boyutlar varlığının istemciye dönülecek veri modeli.
/// Hiyerarşik Children listesi ile alt boyutları da içerebilir.
/// </summary>
public class BoyutDto
{
    /// <summary>
    /// Boyut kaydının benzersiz kimliği (PK).
    /// </summary>
    public int BoyutId { get; set; }

    /// <summary>
    /// Üst boyutun kimliği (nullable). Null ise kök (root) boyut.
    /// </summary>
    public int? UstBoyutId { get; set; }

    /// <summary>
    /// Kullanıcı arayüzündeki hiyerarşi numarası veya ek referans.
    /// </summary>
    public int? BoyutIdHiyerarsi { get; set; }

    /// <summary>
    /// Boyutun kullanıcıya gösterilecek adı.
    /// Çok dilli destek için farka DilAdi ile kullanılır.
    /// </summary>
    public string? BoyutAdi { get; set; }

    /// <summary>
    /// Kısa, kod tabanlı alias adı (örneğin API veya frontend referansı).
    /// </summary>
    public string? BoyutAllias { get; set; }

    /// <summary>
    /// Boyuta ait etiket metinleri (virgülle ayrılmış string).
    /// Filtreleme ve etiket görüntüleme için kullanılır.
    /// </summary>
    public string? BoyutEtiketleri { get; set; }

    /// <summary>
    /// Görsel sıra veya seviye numarası (TreeView gibi...) 
    /// </summary>
    public int? Hiyerarsi { get; set; }

    /// <summary>
    /// Kaydın aktiflik durumu: 0=pasif, 1=aktif, 2=taslak.
    /// </summary>
    public short? Aktif { get; set; }

    /// <summary>
    /// Kayıt dilini belirten metin ("Türkçe", "English" vb.).
    /// Çok dilli sorgulamalarda filtreleme için kullanılır.
    /// </summary>
    public string? DilAdi { get; set; }

    /// <summary>
    /// Kayıt oluşturulma zamanı (UTC).
    /// </summary>
    public DateTime OlusturmaZamani { get; set; }

    /// <summary>
    /// Kaydı oluşturan kullanıcının kimliği veya adı.
    /// </summary>
    public string? OlusturanKisi { get; set; }

    /// <summary>
    /// Son güncelleme zamanı (UTC).
    /// </summary>
    public DateTime? GuncellemeZamani { get; set; }

    /// <summary>
    /// Son güncellemeyi yapan kullanıcının kimliği veya adı.
    /// </summary>
    public string? GuncelleyenKisi { get; set; }

    /// <summary>
    /// Soft-delete bayrağı: true ise silinmiş kabul edilir.
    /// </summary>
    public bool SilindiMi { get; set; }

    /// <summary>
    /// Silinme zamanı (UTC), soft-delete sırasında ayarlanır.
    /// </summary>
    public DateTime? SilinmeTarihi { get; set; }

    /// <summary>
    /// Çeviri ağaç yapısı için alt boyutları içeren liste.
    /// API dönen JSON'da nested olarak gösterilir.
    /// </summary>
    public List<BoyutDto> Children { get; set; } = new();
}

