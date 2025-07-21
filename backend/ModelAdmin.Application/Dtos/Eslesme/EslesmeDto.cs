// ModelAdmin.Application/Dtos/Eslesme/EslesmeDto.cs
// -----------------------------------------------------------------------------
// Bu sınıf, eşleşmeler (model, boyut, kriter, gösterge, seviye vb. ilişkiler)
// için kullanılan veri transfer nesnesidir (DTO).
// Amaç: Veritabanı nesnesini (Entity) doğrudan UI veya servis katmanına
// taşımak yerine, sadece gereken alanları kapsayan sade bir veri yapısı sunmaktır.
//
// Kullanım Yerleri:
// - Eşleşme listeleme, ekleme ve güncelleme işlemlerinde kullanılır.
// - EslesmeService içindeki metotlarda input/output olarak bu yapı taşınır.
// - React frontend tarafında API response/request ile eşleşir.
//
// Neden Gereklidir:
// - Katmanlı mimaride Entity yerine Dto kullanmak best practice’tir.
// - Gereksiz navigation property'ler taşınmaz, daha hızlı ve sade olur.
// -----------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace ModelAdmin.Application.Dtos.Eslesme;

public class EslesmeDto
{
    public int EslesmeId { get; set; }
    public int? ModelId { get; set; }
    public int? BoyutId { get; set; }
    public int? KriterId { get; set; }
    public int? GostergeId { get; set; }
    public int? GostergeCevapId { get; set; }
    public int? GostergeCevabinaOnerilerId { get; set; }
    public int? KullaniciTuruId { get; set; }
    public int? SeviyeId { get; set; }
    public string? Turu { get; set; }
    public int? Agirligi { get; set; }
    public short? GosterimSirasi { get; set; }
    public string? Aciklama { get; set; }
    public short? Aktif { get; set; }
    // Audit alanları
    public DateTime OlusturmaZamani { get; set; }
    public string? OlusturanKisi { get; set; }
    public DateTime? GuncellemeZamani { get; set; }
    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }
    public DateTime? SilinmeTarihi { get; set; }
}
