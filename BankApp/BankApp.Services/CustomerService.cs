using BankApp.Data;
using BankApp.Data.DTOs;
using BankApp.Data.Entities;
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
            q = q?.Trim();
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

        public async Task<int> CreateCustomerAsync(CustomerFormDto customerFormDto)
        {
            var country = CountryInfo.GetCountryByCode(customerFormDto.CountryCode);

            if (country == null)
                throw new ArgumentException("Invalid country code", nameof(customerFormDto));

            var customer = new Customer
            {
                Givenname = customerFormDto.Givenname.Trim(),
                Surname = customerFormDto.Surname.Trim(),
                Gender = customerFormDto.Gender,
                Streetaddress = customerFormDto.Streetaddress.Trim(),
                City = customerFormDto.City.Trim(),
                Zipcode = customerFormDto.Zipcode.Trim(),
                Country = country.Name,
                CountryCode = country.CountryCode,
                Birthday = customerFormDto.Birthday,
                NationalId = customerFormDto.NationalId?.Trim(),
                Telephonecountrycode = country.Telephonecountrycode,
                Telephonenumber = customerFormDto.Telephonenumber?.Trim(),
                Emailaddress = customerFormDto.Emailaddress?.Trim()
            };

            var account = new Account
            {
                Balance = 0,
                Created = DateOnly.FromDateTime(DateTime.Now),
                Frequency = AccountFrequencies.Monthly
            };

            var disposition = new Disposition
            {
                Type = DispositionTypes.Owner,
                Customer = customer,
                Account = account
            };

            _dbContext.Dispositions.Add(disposition);
            await _dbContext.SaveChangesAsync();

            return customer.CustomerId;
        }

        public async Task<CustomerFormDto?> GetCustomerForEditAsync(int id)
        {
            return await _dbContext.Customers
                .Where(c => c.CustomerId == id)
                .Select(c => new CustomerFormDto
                {
                    Givenname = c.Givenname,
                    Surname = c.Surname,
                    Gender = c.Gender,
                    Streetaddress = c.Streetaddress,
                    City = c.City,
                    Zipcode = c.Zipcode,
                    CountryCode = c.CountryCode,
                    Birthday = c.Birthday,
                    NationalId = c.NationalId,
                    Telephonenumber = c.Telephonenumber,
                    Emailaddress = c.Emailaddress
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateCustomerAsync(int id, CustomerFormDto customerFormDto)
        {
            var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null)
                return false;

            var country = CountryInfo.GetCountryByCode(customerFormDto.CountryCode);
            if (country == null)
                throw new ArgumentException("Invalid country code", nameof(customerFormDto));

            customer.Givenname = customerFormDto.Givenname.Trim();
            customer.Surname = customerFormDto.Surname.Trim();
            customer.Gender = customerFormDto.Gender;
            customer.Streetaddress = customerFormDto.Streetaddress.Trim();
            customer.City = customerFormDto.City.Trim();
            customer.Zipcode = customerFormDto.Zipcode.Trim();
            customer.Country = country.Name;
            customer.CountryCode = country.CountryCode;
            customer.Birthday = customerFormDto.Birthday;
            customer.NationalId = customerFormDto.NationalId?.Trim();
            customer.Telephonecountrycode = country.Telephonecountrycode;
            customer.Telephonenumber = customerFormDto.Telephonenumber?.Trim();
            customer.Emailaddress = customerFormDto.Emailaddress?.Trim();

            await _dbContext.SaveChangesAsync();
            return true;
         }
        public async Task<bool> NationalIdExistsAsync(string nationalId, int? exceptCustomerId = null)
        {
            var trimmed = nationalId.Trim();

            return await _dbContext.Customers.AnyAsync(c =>
                c.NationalId == trimmed &&
                (exceptCustomerId == null || c.CustomerId != exceptCustomerId));
        }
    }
}
