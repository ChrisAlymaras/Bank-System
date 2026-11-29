#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using OnlineBankingApplication.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineBankingApplication.Services;
using FluentValidation;
using OnlineBankingApplication.DTOs;

namespace OnlineBankingApplication.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly RoleManager<IdentityRole> _roleManager; // add a role manager to handle database roles later on
        private readonly IUserManagementService _userManagerService; // add user manager service to handle user creation

        public RegisterModel(
            RoleManager<IdentityRole> roleManager, // update constructor for roleManager
            IUserManagementService userManagerService) // update constructor for userManagerService
        {
            _roleManager = roleManager;
            _userManagerService = userManagerService;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public List<SelectListItem> Roles { get; set; } //store roles in a list type to use later on for registration

        public class InputModel
        {
            // first name field
            public string FirstName { get; set; }

            // last name field
            public string LastName { get; set; }

            // address field
            public string Address { get; set; }
            
            // AFM field
            public string AFM { get; set; }

            // phone field
            public string PhoneNumber { get; set; }

            // email field - will also be used as username for login
            public string Email { get; set; }

            // password field
            public string Password { get; set; }

            //confirm password field
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            //add selectedRole field to store admins role choice when registers a new user
            public string SelectedRole { get; set; } = string.Empty;
        }


        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ImportRoles(); // import roles from database to use them in the registration form
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            if (ModelState.IsValid)
            {
                
                var userDto = new UserRegistrationDTO
                {
                    Email = Input.Email,
                    Password = Input.Password,
                    FirstName = Input.FirstName,
                    LastName = Input.LastName,
                    AFM = Input.AFM,
                    Address = Input.Address,
                    PhoneNumber = Input.PhoneNumber,
                    SelectedRole = Input.SelectedRole
                };

                try
                {
                    var result = await _userManagerService.CreateUserAsync(userDto);

                    if (result.Succeeded)
                        return LocalRedirect(returnUrl);

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                catch (FluentValidation.ValidationException ex) //chain some exceptions so as not to throw immediately a general error
                {
                    foreach (var error in ex.Errors)
                    {
                        ModelState.AddModelError($"Input.{error.PropertyName}", error.ErrorMessage); // show red text in the appropriate input field
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"An unexpected error occurred: {ex.Message}"); // then throw the general exception 
                }
                
            }

            // If we got this far, something failed, redisplay form
            //  first re-display role list when null is submitted
            ImportRoles();
            return Page();
        }

        private void ImportRoles()
        {
            // import roles from database to use them in the registration form
            Roles = _roleManager.Roles.Where(r => r.Name != "Admin").Select(r => new SelectListItem { Value = r.Name, Text = r.Name }).ToList();
        }
    }
}
