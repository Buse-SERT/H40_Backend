using AutoMapper;
using ModelAdmin.Domain.Entities;
using ModelAdmin.Application.Dtos.Ulke;

namespace ModelAdmin.Application.Mappings;

public class UlkeProfile : Profile
{
    public UlkeProfile()
    {
        // Entity → DTO
        CreateMap<Ulkeler, UlkeDto>();

        // Create DTO → Entity
        CreateMap<UlkeCreateDto, Ulkeler>()
            .ForMember(dest => dest.OlusturmaZamani, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.OlusturanKisi, opt => opt.MapFrom(src => src.OlusturanKisi));

        // Update DTO → Entity
        CreateMap<UlkeUpdateDto, Ulkeler>()
            .ForMember(dest => dest.GuncellemeZamani, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.GuncelleyenKisi, opt => opt.MapFrom(src => src.GuncelleyenKisi));
    }
}
