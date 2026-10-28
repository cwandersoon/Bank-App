using BankApp.Data.DTOs;
using BankApp.Data.Infrastructure.Paging;

namespace BankApp.Services
{
    public interface ICustomerService
    {
        Task<PagedResult<CustomerSearchResultDto>> SearchCustomersAsync(string? q, string? sortColumn, string? sortOrder, int page);
        Task<CustomerDetailsDto?> GetCustomerDetailsAsync(int customerId);
        Task<int> CreateCustomerAsync(CustomerFormDto customerFormDto);
        Task<CustomerFormDto?> GetCustomerForEditAsync(int id);
        Task<bool> UpdateCustomerAsync(int id, CustomerFormDto customerFormDto);
        Task<bool> NationalIdExistsAsync(string nationalId, int? exceptCustomerId = null);
    }
}
