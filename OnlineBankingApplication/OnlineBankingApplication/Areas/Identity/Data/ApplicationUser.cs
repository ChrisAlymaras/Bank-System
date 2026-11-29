using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace OnlineBankingApplication.Areas.Identity.Data;


public class ApplicationUser : IdentityUser
{
    public string AFM { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public ICollection<Account>? Accounts { get; set; } // a user might have multiple accounts

    public bool IsActive { get; set; } = true; // when deleting users we usually disable and not delete their data
}

