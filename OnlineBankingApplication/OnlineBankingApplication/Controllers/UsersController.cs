using OnlineBankingApplication.Areas.Identity.Data;
using OnlineBankingApplication.DTOs;
using OnlineBankingApplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace OnlineBankingApplication.Controllers
{
    [Authorize(Roles = "Admin,EmployeeUser")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserManagementService _userService;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            IUserManagementService userService)
        {
            _userManager = userManager;
            _userService = userService;
        }

        
        [HttpGet] // get all registered users
        public async Task<IActionResult> Index(string searchedAFM)
        {
            var allUsers = await _userService.GetAllUsersAsync(); // return all users anyway

            if (!string.IsNullOrEmpty(searchedAFM))
                allUsers = allUsers.Where(u => u.AFM == searchedAFM).ToList(); // if there is search term show demanded user
            
            
            return View(allUsers); // show all if no search
        }

        
        [HttpGet] // edit a selected user
        public async Task<IActionResult> Edit(string id)
        {

            // return not found if id not given
            if (string.IsNullOrEmpty(id))
                return NotFound();
            

            // catch user in database
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();
            

            // take all info of selected user to show in the upcomming form 
            // admin/employee sees previus data and knows what to change
            var model = new UserEditDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber ?? "",
                Address = user.Address,
                AFM = user.AFM,
                Email = user.Email ?? ""
            };

            return View(model);
        }



        [HttpPost] // take edit's form data and update the user
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditDTO model)
        {
            try
            {
                var result = await _userService.EditUserAsync(model);

                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));
                

                // email that already exists error my occur
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

            }
            catch (FluentValidation.ValidationException ex) // catch validation exception
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
            }
            catch (Exception ex) // catch general exception
            { 
                ModelState.AddModelError(string.Empty, ex.Message);
            }


            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userService.GetUserDetailsWithAccounts(id); 
            if (user == null)
                return NotFound();

            return View(user);
        }



        [HttpGet] // return the data of user that will be deleted for confirmation
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) 
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) 
                return NotFound();

            return View(user);
        }




        [HttpPost, ActionName("Delete")] // delete a selected user
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id) {
            
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            
            if (user == null)
                return NotFound();

            user.IsActive = false; // disable user
            user.LockoutEnd = DateTimeOffset.MaxValue; // set a long future date that user cannot log in
            await _userManager.UpdateAsync(user); // update changes

            return RedirectToAction(nameof(Index));
        }

    } 
}
