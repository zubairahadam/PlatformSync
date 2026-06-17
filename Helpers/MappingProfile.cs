using AutoMapper;
using PlatformSync.DTOs;
using PlatformSync.Entities;

namespace PlatformSync.Helpers;

public class MappingProfile : Profile
{
    public MappingProfile() 
    {
        CreateMap<PlatformDto, Platform>();
        CreateMap<WellDto, Well>();

        CreateMap<PlatformDummyDto, Platform>()
            .ForMember(
                dest => dest.UpdatedAt,
                opt => opt.MapFrom(src => src.LastUpdate));

        CreateMap<WellDummyDto, Well>()
            .ForMember(
                dest => dest.UpdatedAt,
                opt => opt.MapFrom(src => src.LastUpdate));
    }
}
