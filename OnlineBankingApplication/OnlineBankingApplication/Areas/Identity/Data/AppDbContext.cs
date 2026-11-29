using OnlineBankingApplication.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace OnlineBankingApplication.Areas.Identity.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts { get; set; }
    public DbSet<Currency> Currency { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // set currency array ath the time of database creation
        builder.Entity<Currency>().HasData(
            new Currency
            {
                Id = 1, // currency is an onw-row array
                AUD = 1.65m,
                CHF = 0.92m,
                GBP = 0.87m,
                USD = 1.18m // set a value to prevent faults - later on it will be replaced with fixer io rate
            }
        );
    }
}
