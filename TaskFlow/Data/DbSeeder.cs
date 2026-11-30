using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using TaskFlow.Models;

namespace TaskFlow.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(
            IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = serviceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var configuration = serviceProvider
                .GetRequiredService<IConfiguration>();

            // Create the two application roles
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!roleResult.Succeeded)
                    {
                        throw new Exception(
                            "Could not create role: " +
                            string.Join(", ",
                                roleResult.Errors.Select(e => e.Description)));
                    }
                }
            }

            // Read administrator details from appsettings.json
            var adminEmail = configuration["AdminSeed:Email"];
            var adminPassword = configuration["AdminSeed:Password"];
            var adminName = configuration["AdminSeed:FullName"];

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword) ||
                string.IsNullOrWhiteSpace(adminName))
            {
                throw new InvalidOperationException(
                    "Administrator seed settings are missing from appsettings.json.");
            }

            // Check whether the administrator already exists
            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = adminName,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(
                    admin, adminPassword);

                if (!createResult.Succeeded)
                {
                    throw new Exception(
                        "Could not create administrator: " +
                        string.Join(", ",
                            createResult.Errors.Select(e => e.Description)));
                }
            }

            // Ensure the administrator has the Admin role
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin, "Admin");

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        "Could not assign Admin role: " +
                        string.Join(", ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}