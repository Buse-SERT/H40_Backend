// ModelAdmin.Api.Profiles/BoyutProfile.cs
// -------------------------------------------------
// Bu dosya, AutoMapper kullanarak Boyutlar varlık sınıfı ile
// Boyut DTO'ları (BoyutDto, BoyutCreateDto, BoyutUpdateDto)
// arasındaki eşlemeleri (mapping) tanımlar.
// Mapping profilleri, Entity ↔ DTO dönüşümlerini merkezi olarak yönetir.

using System;
using AutoMapper;
using ModelAdmin.Domain.Entities;     // Boyutlar varlık sınıfı
using ModelAdmin.Application.Dtos.Boyut;       // Boyut DTO'ları

namespace ModelAdmin.Application.Mappings;

/// <summary>
/// Boyutlar için AutoMapper profili.
/// - Entity → DTO dönüşümleri
/// - Create/Update DTO → Entity dönüşümleri
/// </summary>
public class BoyutProfile : Profile
{
    public BoyutProfile()
    {
        // 1) Entity (Boyutlar) → DTO (BoyutDto)
        //    Children alanı servis katmanında doldurulacağı için Ignore edilir.
        CreateMap<Boyutlar, BoyutDto>()
            .ForMember(dest => dest.Children, opt => opt.Ignore());

        // 2) Create DTO (BoyutCreateDto) → Entity (Boyutlar)
        //    Oluşturma zamanı UTC olarak ayarlanır.
        CreateMap<BoyutCreateDto, Boyutlar>()
            .ForMember(
                dest => dest.OlusturmaZamani,
                opt => opt.MapFrom(_ => DateTime.UtcNow)
            );

        // 3) Update DTO (BoyutUpdateDto) → Entity (Boyutlar)
        //    Güncelleme zamanı UTC olarak ayarlanır.
        CreateMap<BoyutUpdateDto, Boyutlar>()
            .ForMember(
                dest => dest.GuncellemeZamani,
                opt => opt.MapFrom(_ => DateTime.UtcNow)
            );
    }
}

