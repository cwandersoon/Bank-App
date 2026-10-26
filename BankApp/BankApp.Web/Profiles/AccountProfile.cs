using AutoMapper;
using BankApp.Data.DTOs;
using BankApp.Web.ViewModels;

namespace BankApp.Web.Profiles
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<AccountDetailsDto, AccountDetailsViewModel>();
            CreateMap<TransactionDto, TransactionViewModel>();
        }
    }
}
