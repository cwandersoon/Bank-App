using AutoMapper;
using BankApp.Data.DTOs;
using BankApp.Web.ViewModels;

namespace BankApp.Web.Profiles
{
    public class CountryStatisticsProfile : Profile
    {
        public CountryStatisticsProfile()
        {
            CreateMap<CountryStatisticsDto, CountryStatisticsViewModel>();
            CreateMap<TopCustomerDto, TopCustomerViewModel>();
        }
    }
}
