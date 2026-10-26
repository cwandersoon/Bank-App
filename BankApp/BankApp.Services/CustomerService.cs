using BankApp.Data;
using BankApp.Data.DTOs;
using BankApp.Data.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _dbContext;
        public CustomerService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PagedResult<CustomerSearchResultDto>> SearchCustomersAsync(string? q, string? sortColumn, string? sortOrder, int page)
        {
            var query = _dbContext.Customers.AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                query = query.Where(c => c.Givenname.Contains(q) || c.Surname.Contains(q) || c.City.Contains(q) || (c.Givenname + " " + c.Surname).Contains(q));
            }

            var dtoQuery = query.Select(c => new CustomerSearchResultDto
            {
                CustomerId = c.CustomerId,
                NationalId = c.NationalId,
                Givenname = c.Givenname,
                Surname = c.Surname,
                Streetaddress = c.Streetaddress,
                City = c.City
            });

            dtoQuery = (sortColumn, sortOrder) switch
            {
                ("National Id", "desc") => dtoQuery.OrderByDescending(c => c.NationalId),
                ("National Id", _) => dtoQuery.OrderBy(c => c.NationalId),
                ("Name", "desc") => dtoQuery.OrderByDescending(c => c.Surname).ThenByDescending(c => c.Givenname),
                ("Name", _) => dtoQuery.OrderBy(c => c.Surname).ThenBy(c => c.Givenname),
                ("Address", "desc") => dtoQuery.OrderByDescending(c => c.Streetaddress),
                ("Address", _) => dtoQuery.OrderBy(c => c.Streetaddress),
                ("City", "desc") => dtoQuery.OrderByDescending(c => c.City),
                ("City", _) => dtoQuery.OrderBy(c => c.City),
                ("Customer Id", "desc") => dtoQuery.OrderByDescending(c => c.CustomerId),
                _ => dtoQuery.OrderBy(c => c.CustomerId)
            };

            return await dtoQuery.GetPagedAsync(page, 50);
        }

        public async Task<CustomerDetailsDto?> GetCustomerDetailsAsync(int customerId)
        {
            return await _dbContext.Customers
                 .Where(c => c.CustomerId == customerId)
                 .Select(c => new CustomerDetailsDto
                 {
                     CustomerId = c.CustomerId,
                     Gender = c.Gender,
                     Givenname = c.Givenname,
                     Surname = c.Surname,
                     Streetaddress = c.Streetaddress,
                     City = c.City,
                     Zipcode = c.Zipcode,
                     Country = c.Country,
                     CountryCode = c.CountryCode,
                     Birthday = c.Birthday,
                     NationalId = c.NationalId,
                     Telephonecountrycode = c.Telephonecountrycode,
                     Telephonenumber = c.Telephonenumber,
                     Emailaddress = c.Emailaddress,
                     Accounts = c.Dispositions
                         .OrderBy(d => d.AccountId)
                         .Select(d => new CustomerAccountDto
                         {
                             AccountId = d.AccountId,
                             Type = d.Type,
                             Frequency = d.Account.Frequency,
                             Created = d.Account.Created,
                             Balance = d.Account.Balance
                         })
                         .ToList(),
                     TotalBalance = c.Dispositions.Sum(d => d.Account.Balance)
                 })
                 .FirstOrDefaultAsync();
        }
    }
}
