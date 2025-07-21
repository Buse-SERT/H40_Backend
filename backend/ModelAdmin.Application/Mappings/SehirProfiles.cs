using AutoMapper;
using ModelAdmin.Domain.Entities;
using ModelAdmin.Application.Dtos.Sehir;

namespace ModelAdmin.Application.Mappings;

public class SehirProfile : Profile
{
    public SehirProfile()
    {
        CreateMap<Sehirler, SehirDto>();
        CreateMap<SehirCreateDto, Sehirler>()
            .ForMember(dest => dest.OlusturmaZamani, opt => opt.MapFrom(_ => DateTime.UtcNow));
        CreateMap<SehirUpdateDto, Sehirler>()
            .ForMember(dest => dest.GuncellemeZamani, opt => opt.MapFrom(_ => DateTime.UtcNow));
    }
}
