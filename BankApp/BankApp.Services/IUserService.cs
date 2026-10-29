using BankApp.Data.DTOs;
using Microsoft.AspNetCore.Identity;

namespace BankApp.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(string id);
        Task<IdentityResult> CreateUserAsync(UserFormDto userFormDto);
        Task<IdentityResult> UpdateUserAsync(string id, UserFormDto userFormDto);
        Task<IdentityResult> DeleteUserAsync(string id);
    }
}
