using AutoMapper;
using ModelAdmin.Domain.Entities;
using ModelAdmin.Application.Dtos.Dil;

namespace ModelAdmin.Application.Mappings;

public class DilProfile : Profile
{
    public DilProfile()
    {
        // Entity → DTO
        CreateMap<Diller, DilDto>();

        // Create DTO → Entity
        CreateMap<DilCreateDto, Diller>()
            .ForMember(dest => dest.OlusturmaZamani, opt => opt.MapFrom(_ => DateTime.UtcNow));

        // Update DTO → Entity
        CreateMap<DilUpdateDto, Diller>()
            .ForMember(dest => dest.GuncellemeZamani, opt => opt.MapFrom(_ => DateTime.UtcNow));
    }
}
