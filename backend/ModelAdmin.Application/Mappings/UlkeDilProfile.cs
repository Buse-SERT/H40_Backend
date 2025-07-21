using AutoMapper;
using ModelAdmin.Domain.Entities;
using ModelAdmin.Application.Dtos.UlkeDil;

namespace ModelAdmin.Application.Mappings;

public class UlkeDilProfile : Profile
{
    public UlkeDilProfile()
    {
        // Entity → DTO
        CreateMap<UlkeDil, UlkeDilDto>();

        // Create DTO → Entity
        CreateMap<UlkeDilCreateDto, UlkeDil>()
            .ForMember(dest => dest.OlusturmaZamani, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.OlusturanKisi, opt => opt.MapFrom(src => src.OlusturanKisi));

        // Update DTO → Entity
        CreateMap<UlkeDilUpdateDto, UlkeDil>()
            .ForMember(dest => dest.GuncellemeZamani, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.GuncelleyenKisi, opt => opt.MapFrom(src => src.GuncelleyenKisi));
    }
}
