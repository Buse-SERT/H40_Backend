// ModelAdmin.Application/Mappings/EslesmeProfiles.cs
// -----------------------------------------------------------------------------
// Bu sınıf, AutoMapper kütüphanesini kullanarak Eslesmeler entity'si ile
// EslesmeListDto arasında otomatik veri dönüşüm kurallarını tanımlar.
// Mapping işlemleri sayesinde manuel DTO dönüştürmeye gerek kalmaz.
// Projede kullanılan tüm eşleşme verileri için ViewModel dönüşümleri burada yapılır.
//
// Kullanıldığı yerler:
// - Servis katmanında (_mapper.Map<EslesmeListDto>(entity)) çağrıldığında
//   buradaki kurallar çalışır.
// - AutoMapper startup'ta bu profile'ı tanıyarak uygulama geneline yayar.
// -----------------------------------------------------------------------------

using System;
using AutoMapper;
using ModelAdmin.Domain.Entities;     
using ModelAdmin.Application.Dtos.Eslesme;       

namespace ModelAdmin.Application.Mappings;

public class EslesmeProfiles : Profile
{
    public EslesmeProfiles()
    {
        // Eslesmeler entity'sini EslesmeListDto'ya dönüştürmek için kural seti
        CreateMap<Eslesmeler, EslesmeListDto>()
            // Model adı, ilişkili model tablosundaki ModelResmiAdi üzerinden alınır
            .ForMember(dest => dest.ModelAdi, opt => opt.MapFrom(src => src.Model != null ? src.Model.ModelResmiAdi : null))
            // Boyut adı, ilişkili boyut tablosundaki BoyutAdi üzerinden alınır
            .ForMember(dest => dest.BoyutAdi, opt => opt.MapFrom(src => src.Boyut != null ? src.Boyut.BoyutAdi : null))
            // Kriter adı, ilişkili kriter tablosundaki KriterAdi üzerinden alınır
            .ForMember(dest => dest.KriterAdi, opt => opt.MapFrom(src => src.Kriter != null ? src.Kriter.KriterAdi : null))
            // Gösterge adı, ilişkili gösterge tablosundaki GostergeAdi üzerinden alınır
            .ForMember(dest => dest.GostergeAdi, opt => opt.MapFrom(src => src.Gosterge != null ? src.Gosterge.GostergeAdi : null))
            
            // (İleride dil desteği eklenirse açılabilir)
            //.ForMember(dest => dest.DilAdi, opt => opt.MapFrom(src => src.Dil != null ? src.Dil.DilAdi : null))

            // DTO'dan entity'ye dönüşüm de aktif olur
            .ReverseMap();
    }
}
