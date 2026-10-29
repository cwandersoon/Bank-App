using AutoMapper;
using BankApp.Data.DTOs;
using BankApp.Web.ViewModels;

namespace BankApp.Web.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserDto, UserListViewModel>();
            CreateMap<UserDto, UserEditViewModel>();
            CreateMap<UserCreateViewModel, UserFormDto>();
            CreateMap<UserEditViewModel, UserFormDto>()
             .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.NewPassword));
        }
    }
}
