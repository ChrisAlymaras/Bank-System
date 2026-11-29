using FluentValidation;
using Humanizer;
using OnlineBankingApplication.Areas.Identity.Data;
using OnlineBankingApplication.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace OnlineBankingApplication.Services
{
    public class UserManagementService:IUserManagementService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IValidator<UserRegistrationDTO> _createValidator;
        private readonly IValidator<UserEditDTO> _editValidator;

        public UserManagementService(
            AppDbContext context,
            UserManager<ApplicationUser> userManager, 
            IValidator<UserRegistrationDTO> createValidator,
            IValidator<UserEditDTO> editValidator)
        {
            _context = context; 
            _userManager = userManager;
            _createValidator = createValidator;
            _editValidator = editValidator;
        }

        public async Task<IdentityResult> CreateUserAsync(UserRegistrationDTO userDto)
        {
            await _createValidator.ValidateAndThrowAsync(userDto);

            var user = new ApplicationUser
            {
                UserName = userDto.Email,
                Email = userDto.Email,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                AFM = userDto.AFM,
                Address = userDto.Address,
                PhoneNumber = userDto.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, userDto.Password);
            if (result.Succeeded && !string.IsNullOrEmpty(userDto.SelectedRole))
            {
                await _userManager.AddToRoleAsync(user, userDto.SelectedRole);
            }
            return result;
        }

        public async Task<IdentityResult> EditUserAsync(UserEditDTO userDto)
        {
            // pass dto to validator 
            await _editValidator.ValidateAndThrowAsync(userDto);

            // catch user 
            var user = await _userManager.FindByIdAsync(userDto.Id);
            
            if (user==null) //check exception
            {
                var error = new IdentityError { Description = "User not found: Search for a registered user" };
                return IdentityResult.Failed(error);
            }

            // update fields ! NOT ID !  ID is used only for search
            user.FirstName = userDto.FirstName;
            user.LastName = userDto.LastName;
            user.PhoneNumber = userDto.PhoneNumber;
            user.Address = userDto.Address;
            user.AFM = userDto.AFM;

            // Identity fields like username and email are updated through userManager
            if(user.Email != userDto.Email) // check if email changed 
            {
                var emailToken = await _userManager.GenerateChangeEmailTokenAsync(user, userDto.Email);
                var emailResult = await _userManager.ChangeEmailAsync(user, userDto.Email, emailToken);

                if (!emailResult.Succeeded)
                    return emailResult;

                var usernameResult = await _userManager.SetUserNameAsync(user, userDto.Email);
                
                if (!usernameResult.Succeeded) 
                    return usernameResult;
            }

            return await _userManager.UpdateAsync(user);
        }

        public async Task<List<ApplicationUser>> GetAllUsersAsync()
        {
            var customers = await _userManager.GetUsersInRoleAsync("CustomerUser");
            var employees = await _userManager.GetUsersInRoleAsync("EmployeeUser");

            // return only active users
            return customers.Concat(employees).Where(user=>user.IsActive).ToList();
        }

        public async Task<ApplicationUser?> GetUserDetailsWithAccounts(string Id)
        {
            var user = await _context.Users.Include(user=>user.Accounts).FirstOrDefaultAsync(user=>user.Id == Id);
            return user;
        }

    }
}
