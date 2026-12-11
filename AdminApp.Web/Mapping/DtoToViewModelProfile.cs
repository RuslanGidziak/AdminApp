using AdminApp.BLL.DTO;
using AdminApp.Web.Models;
using AutoMapper;

namespace AdminApp.Web.Mapping;

// AutoMapper: DTO → модель представлення
public class DtoToViewModelProfile : Profile
{
    public DtoToViewModelProfile()
    {
        CreateMap<UserDto, UserDisplayViewModel>()
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.IsAdmin ? "Адміністратор" : "Користувач"))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.IsActive ? "Активний" : "Заблокований"));

        CreateMap<UsersFilterViewModel, UserQueryDto>();
    }
}
