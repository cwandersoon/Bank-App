using AutoMapper;
using BankApp.Data.DTOs;
using BankApp.Web.ViewModels;

namespace BankApp.Web.Profiles
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<CustomerSearchResultDto, CustomerSearchViewModel>();
            CreateMap<CustomerDetailsDto, CustomerDetailsViewModel>();
            CreateMap<CustomerAccountDto, CustomerAccountViewModel>();
            CreateMap<CustomerFormViewModel, CustomerFormDto>().ReverseMap();
        }
    }
}
