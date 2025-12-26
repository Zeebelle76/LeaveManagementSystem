using Microsoft.AspNetCore.Identity;

namespace LeaveManagementSystem.Data
{
    public class SeedingData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Admin", "Employee" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Create Default Admin
            if (await userManager.FindByEmailAsync("admin@technova.com") == null)
            {
                var user = new IdentityUser
                {
                    UserName = "admin@technova.com",
                    Email = "admin@technova.com",
                    EmailConfirmed = true
                };
                // Password must have uppercase, lowercase, digit, and symbol
                // Inside SeedingData.cs Initialize method
                var result = await userManager.CreateAsync(user, "Admin123!"); // Must have 'await'
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin"); // Must have 'await'
                }
            }
        }
        }
}
