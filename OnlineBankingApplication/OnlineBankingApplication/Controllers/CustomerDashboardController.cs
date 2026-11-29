using OnlineBankingApplication.Areas.Identity.Data;
using OnlineBankingApplication.DTOs;
using OnlineBankingApplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace OnlineBankingApplication.Controllers
{
    [Authorize(Roles = "CustomerUser,EmployeeUser")]
    public class CustomerDashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITransactionManagementService _transactionManager; 
        private readonly ICurrencyService _currencyService;

        public CustomerDashboardController(AppDbContext context,
            UserManager<ApplicationUser> userManager,
            ITransactionManagementService transactionManager,
            ICurrencyService currencyService)
        {
            _context = context;
            _userManager = userManager;
            _transactionManager = transactionManager;
            _currencyService = currencyService; 
        }

        // index shows user accounts - its like the home board - so index will take into consideration the selected currency 
        [HttpGet]
        public async Task<IActionResult> Index(string currency = "EUR")
        {
            var userAccounts = await LoadUserAccounts(); // request user accounts
            var ratesResponse = await _currencyService.GetRatesAsync(); // request rates
            
            // declare symbol to join together with amount
            string symbol = "€";

            if (ratesResponse != null && currency != "EUR" && ratesResponse.Rates.ContainsKey(currency))
            {

                decimal rate = ratesResponse.Rates[currency]; // set selected rate
                switch (currency) // set respective symbol
                {
                    case "USD":
                        symbol = "$"; break;
                    case "GBP":
                        symbol = "£"; break;
                    case "AUD":
                        symbol = "A$"; break;
                    case "CHF":
                        symbol = "CHF"; break;
                }

                // calculate new amounts
                foreach (var account in userAccounts)
                {
                    account.Balance = account.Balance * rate;
                }
            }
            else
            {
                // default values
                currency = "EUR";
                symbol = "€";
            }

            ViewBag.SelectedCurrency = currency;
            ViewBag.CurrencySymbol = symbol;

            return View(userAccounts);
        }

        [HttpGet]
        public async Task<IActionResult> InternalTransfer()
        {
            var accounts = await LoadUserAccounts();

            if (accounts.Count < 2)
            {
                ViewBag.NotEnoughAccounts = true;
                return View();
            }

            await LoadAccountsDropdown();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> InternalTransfer(InternalTransferDTO model)
        {
            
            if (!ModelState.IsValid)
            {
                await LoadAccountsDropdown(model.SenderAccountId);
                return View(model);
            }

            var userId = _userManager.GetUserId(User)!;

            // try make the internal transfer
            var result = await _transactionManager.InternalTransferAsync(model, userId);
            if (result.Succeeded) {
                TempData["SuccessMessage"] = "Transfer completed successfully";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            await LoadAccountsDropdown(model.SenderAccountId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalTransfer(string senderAccountId)
        {
            var accounts = await LoadUserAccounts();

            if (!accounts.Any())
            {
                ViewBag.NoAccounts = true;
                return View(new ExternalTransferDTO()); // return null dto so as not to hit exception in post external transfer
            }

            await LoadAccountsDropdown(senderAccountId);

            var model = new ExternalTransferDTO();
            if (!string.IsNullOrEmpty(senderAccountId))
            {
                model.SenderAccountId = senderAccountId;
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExternalTransfer(ExternalTransferDTO model)
        {
            if (!ModelState.IsValid)
            {
                await LoadAccountsDropdown(model.SenderAccountId);
                return View(model);
            }

            var userId = _userManager.GetUserId(User)!;
            var result = await _transactionManager.ExternalTransferAsync(model, userId);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Transfer completed successfully";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            await LoadAccountsDropdown(model.SenderAccountId);
            return View(model);
        }

        private async Task LoadAccountsDropdown(object? selectedAccountId = null)
        {
            // load accounts of loged in user
            var myAccounts = await LoadUserAccounts();

            // make the drop down
            ViewBag.AccountsList = new SelectList(myAccounts.Select(a => new {
                Id = a.Id,
                Display = $"{a.AccountNumber} ({a.Type}) - {a.Balance:C2}"
            }), "Id", "Display", selectedAccountId);
        }

        public async Task<List<Account>> LoadUserAccounts()
        {
            var userId = _userManager.GetUserId(User);
            return await _context.Accounts.Where(acc => acc.AppUserId == userId).ToListAsync();
        }
    }
}