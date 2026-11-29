using OnlineBankingApplication.Areas.Identity.Data;
using OnlineBankingApplication.DTOs;
using Microsoft.AspNetCore.Identity;

namespace OnlineBankingApplication.Services
{
    public interface IUserManagementService
    {
        Task<IdentityResult> CreateUserAsync(UserRegistrationDTO userDto);
        Task<IdentityResult> EditUserAsync(UserEditDTO userDto);
        Task<List<ApplicationUser>> GetAllUsersAsync();

        Task<ApplicationUser?> GetUserDetailsWithAccounts(string Id);
    }
}
