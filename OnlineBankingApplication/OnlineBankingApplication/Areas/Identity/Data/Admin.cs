using Microsoft.AspNetCore.Identity;

namespace OnlineBankingApplication.Areas.Identity.Data
{
    public static class Admin
    {
        public static async Task Seed(IServiceProvider serviceProvider) //dependency injection to service provider
        {
            //set a role manager and a user manager
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();

            // create roles
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin")); // create admin if not exists
            }
            if (!await roleManager.RoleExistsAsync("CustomerUser"))
            {
                await roleManager.CreateAsync(new IdentityRole("CustomerUser")); // create user if not exists
            }
            if (!await roleManager.RoleExistsAsync("EmployeeUser"))
            {
                await roleManager.CreateAsync(new IdentityRole("EmployeeUser")); // create employee user if not exists
            }

            // declare admin email and password as set in appsettings.json
            string? adminEmail = configuration["AdminSeed:Email"];
            string? password = configuration["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            // check if admin already exists
            var adminIsRegistered = await userManager.FindByEmailAsync(adminEmail);

            if (adminIsRegistered == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Owner",
                    LastName = "Owner",
                    AFM = "000000000",
                    Address = "Admin",
                    PhoneNumber = "0000000000"
                };

                //create user admin and add to database
                var result = await userManager.CreateAsync(admin, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin"); // add administrator role to admin user
                }
            }
        }        
    }
}
