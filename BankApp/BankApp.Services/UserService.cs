using BankApp.Data.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<IdentityUser> _userManager;
        public UserService(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var result = new List<UserDto>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    Role = roles.FirstOrDefault() ?? string.Empty
                });
            }
            return result;
        }

        public async Task<UserDto?> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);
            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Role = roles.FirstOrDefault() ?? string.Empty
            };
        }

        public async Task<IdentityResult> CreateUserAsync(UserFormDto userFormDto)
        {
            if (string.IsNullOrWhiteSpace(userFormDto.Password))
                return Failed("Password is required");

            var email = userFormDto.Email.Trim();
            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, userFormDto.Password);
            if (!result.Succeeded)
                return result;

            return await _userManager.AddToRoleAsync(user, userFormDto.Role);
        }

        public async Task<IdentityResult> UpdateUserAsync(string id, UserFormDto userFormDto)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return Failed("User not found");

            var email = userFormDto.Email.Trim();
            var existing = await _userManager.FindByEmailAsync(email);
            if (existing != null && existing.Id != user.Id)
                return Failed("Email is already taken.");

            if (!string.IsNullOrWhiteSpace(userFormDto.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, userFormDto.Password);
                if (!passwordResult.Succeeded)
                    return passwordResult;
            }

            user.Email = email;
            user.UserName = email;
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return updateResult;

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (!currentRoles.Contains(userFormDto.Role))
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                if (!removeResult.Succeeded)
                    return removeResult;

                return await _userManager.AddToRoleAsync(user, userFormDto.Role);
            }

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> DeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return Failed("User not found");

            return await _userManager.DeleteAsync(user);
        }

        private static IdentityResult Failed(string description)
        {
           return IdentityResult.Failed(new IdentityError { Description = description });
        }
    }
}
