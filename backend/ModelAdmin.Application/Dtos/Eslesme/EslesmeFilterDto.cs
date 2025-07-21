// ModelAdmin.Application/Dtos/Eslesme/EslesmeFilterDto.cs
// -----------------------------------------------------------------------------
// Bu DTO, Eslesmeler verisi üzerinde filtreleme yapmak için kullanılır.
// ModelNavigasyonu gibi ekranlarda filtre (Model, Boyut, Kriter, Gösterge vs.) uygulanmasını sağlar.
// Ek olarak çoklu dil desteği için, ilgili metin tablolarındaki DilAdi üzerinden filtreleme yapılmasına olanak tanır.
// Sayfalama ve anahtar kelime araması gibi ek filtreler için genişletilebilir.
// -----------------------------------------------------------------------------


using System;
using System.Collections.Generic;

namespace ModelAdmin.Application.Dtos.Eslesme
{
    public class EslesmeFilterDto
    {
        public int? ModelId { get; set; }
        public int? BoyutId { get; set; }
        public int? KriterId { get; set; }
        public int? GostergeId { get; set; }
        public string? DilAdi { get; set; }  // Çoklu dil desteği varsa
        public short? Aktif { get; set; } // 1 = Aktif, 0 = Pasif, null = Tümü
        public string? AnahtarKelime { get; set; } // İsimle arama (model/kriter vs.)
        
        // Eğer sayfalama da eklemek istersen:
        public int? Sayfa { get; set; } // opsiyonel
        public int? SayfaBoyutu { get; set; } // opsiyonel
    }
}
