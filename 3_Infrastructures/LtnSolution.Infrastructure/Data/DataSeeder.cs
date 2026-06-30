using LtnSolution.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace LtnSolution.Infrastructure.Data
{
    public static class DataSeeder
    {
        public static async Task SeedData(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            // 1. Khởi tạo Roles
            string[] roleNames = { "Admin", "Manager", "Staff" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new AppRole(roleName));
            }

            // 2. Tạo User Admin
            if (await userManager.FindByNameAsync("Admin") == null)
            {
                var admin = new AppUser { UserName = "Admin", Email = "admin@ltn.com" };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // 3. Tạo User thường (Staff)
            if (await userManager.FindByNameAsync("user") == null)
            {
                var user = new AppUser { UserName = "user", Email = "user@ltn.com" };
                await userManager.CreateAsync(user, "Admin@123");
                await userManager.AddToRoleAsync(user, "Staff");
            }
        }
    }
}