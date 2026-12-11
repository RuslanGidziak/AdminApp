using AdminApp.BLL.DTO;
using AdminApp.DAL.Entities;
using AutoMapper;

namespace AdminApp.BLL.Mapping;

// AutoMapper: сутність → DTO
public class EntityToDtoProfile : Profile
{
    public EntityToDtoProfile()
    {
        CreateMap<AppUser, UserDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty))
            .ForMember(dest => dest.IsAdmin, opt => opt.Ignore());
    }
}
