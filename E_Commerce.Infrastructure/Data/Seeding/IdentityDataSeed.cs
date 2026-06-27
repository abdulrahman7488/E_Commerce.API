using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure.Data.Seeding;

public static class IdentityDataSeed
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Seed Roles
        if (!roleManager.Roles.Any())
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
        }

        // Seed Users
        if (!userManager.Users.Any())
        {
            var user = new ApplicationUser
            {
                DisplayName = "Mohamed",
                Email = "mohamed@gmail.com",
                UserName = "mohamed@gmail.com",
                PhoneNumber = "01000000000"
            };

            await userManager.CreateAsync(user, "Pa$$w0rd");
            await userManager.AddToRoleAsync(user, "SuperAdmin");
        }
    }
}
