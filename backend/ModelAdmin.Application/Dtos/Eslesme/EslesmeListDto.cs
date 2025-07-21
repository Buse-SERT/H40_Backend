// ModelAdmin.Application/Dtos/Eslesme/EslesmeListDto.cs
// -----------------------------------------------------------------------------
// Bu DTO, eşleşmeleri listelemek için kullanılır. 
// Eslesmeler tablosuna JOIN yapılan diğer varlıklardan (Model, Boyut, Kriter, vb.)
// gelen ad bilgileri ile birlikte sadeleştirilmiş bir görünüm sağlar.
// Genellikle admin paneli gibi ekranlarda tablo şeklinde gösterim için uygundur.
// -----------------------------------------------------------------------------


using System;
using System.Collections.Generic;

namespace ModelAdmin.Application.Dtos.Eslesme;

public class EslesmeListDto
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

    // JOIN ile gelen gösterim alanları (UI için)
    public string? ModelAdi { get; set; }
    public string? BoyutAdi { get; set; }
    public string? KriterAdi { get; set; }
    public string? GostergeAdi { get; set; }
    public string? GostergeCevapAdi { get; set; }
    public string? GostergeCevabinaOneri { get; set; }
    public string? KullaniciTuruAdi { get; set; }
    public string? SeviyeAdi { get; set; }
    public string? DilAdi { get; set; }

    // Audit alanları
    public DateTime OlusturmaZamani { get; set; }
    public string? OlusturanKisi { get; set; }
    public DateTime? GuncellemeZamani { get; set; }
    public string? GuncelleyenKisi { get; set; }

    public bool SilindiMi { get; set; }
    public DateTime? SilinmeTarihi { get; set; }
}
