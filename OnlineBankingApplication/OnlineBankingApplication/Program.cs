using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineBankingApplication.Areas.Identity.Data;
using OnlineBankingApplication.Areas.Identity.Pages.Account;
using FluentValidation;
using OnlineBankingApplication.Validators;
using OnlineBankingApplication.Services;
using OnlineBankingApplication.DTOs;

namespace OnlineBankingApplication
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // add db context
            var connectionString = builder.Configuration.GetConnectionString("AppDbContextConnection")
                ?? throw new InvalidOperationException("Connection string 'AppDbContextConnection' not found.");
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

            // add validator for user registration and edit
            builder.Services.AddScoped<IValidator<UserRegistrationDTO>, UserRegistrationValidator>();
            builder.Services.AddScoped<IValidator<UserEditDTO>, UserEditValidator>();

            // add roles and set RequireConfirmedAccount to false in order to allow non confirmed emails for better testing
            builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>();

            // add user and transaction manager services
            builder.Services.AddScoped<IUserManagementService, UserManagementService>();
            builder.Services.AddScoped<ITransactionManagementService, TransactionManagementService>();

            // add currency manager service
            builder.Services.AddHttpClient<ICurrencyService, CurrencyService>();

            // add razor pages 
            builder.Services.AddRazorPages();

            var app = builder.Build();


            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    await Admin.Seed(services);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "Could not seed database");
                }
            }

            if (!app.Environment.IsDevelopment())
                {
                    app.UseExceptionHandler("/Home/Error");
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseRouting();

                app.UseAuthorization();

                app.MapStaticAssets();
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}")
                    .WithStaticAssets();

                app.MapRazorPages();
                app.Run();
            }
        }
    }