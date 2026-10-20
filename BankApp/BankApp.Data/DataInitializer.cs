using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Data
{
    public class DataInitializer
    {
        private readonly ApplicationDbContext _dbcontext;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DataInitializer(ApplicationDbContext dbContext, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _dbcontext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task SeedDataAsync()
        {
            await _dbcontext.Database.MigrateAsync();
            await SeedRolesAsync();
            await SeedUsersAsync();
        }

        private async Task SeedRolesAsync()
        {
            await AddRoleIfNotExistsAsync(Roles.Admin);
            await AddRoleIfNotExistsAsync(Roles.Cashier);
        }

        private async Task SeedUsersAsync()
        {
            await AddUserIfNotExistsAsync("robert.johansson@admin.se", "Abc123#", Roles.Admin);
            await AddUserIfNotExistsAsync("robert.johansson@cashier.se", "Abc123#", Roles.Cashier);
        }

        private async Task AddRoleIfNotExistsAsync(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        private async Task AddUserIfNotExistsAsync(string email, string password, string role)
        {
            if (await _userManager.FindByEmailAsync(email) != null)
            {
                return;
            }

            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            await _userManager.AddToRoleAsync(user, role);
        }
    }   
}
