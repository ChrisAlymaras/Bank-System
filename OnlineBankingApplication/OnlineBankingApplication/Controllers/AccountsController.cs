using Humanizer;
using OnlineBankingApplication.Areas.Identity.Data;
using OnlineBankingApplication.DTOs;
using OnlineBankingApplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineBankingApplication.Controllers
{
    [Authorize(Roles = "Admin,EmployeeUser")]
    public class AccountsController : Controller 
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager; // add user manager to retrieve and handle user roles

        public AccountsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager; // update constructor
        }

        // make a dropdown menu for registered users
        private async Task UsersDropDownList() {
            var customerUsers = await _userManager.GetUsersInRoleAsync("CustomerUser"); // get all customer users
            var employeeUsers = await _userManager.GetUsersInRoleAsync("EmployeeUser"); // get all employee users
            var allUsers = customerUsers.Concat(employeeUsers).Where(user=>user.IsActive);
            ViewBag.CustomersList = allUsers.Select(u => new SelectListItem // make registered users a dropdown menu
            {
                Value = u.Id,
                Text = $"{u.AFM} - {u.FirstName} {u.LastName}"
            }).ToList();
        }

        // make another dropdown menu for account types
        private void TypesDropDownList()
        {
            var types = from AccountType type in Enum.GetValues(typeof(AccountType))
                        select new { ID = (int)type, Name = type.ToString() };

            ViewBag.AccountTypeList = new SelectList(types, "ID", "Name");
        }

        //  get all accounts
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Accounts.ToListAsync());
        }

        // GET: Accounts/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        // GET: Accounts/Create
        public async Task<IActionResult> Create()
        {
            // get account types
            await UsersDropDownList();
            TypesDropDownList();
            return View();
        }

        // POST: Accounts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Balance,AccountNumber,Branch,Type,AppUserId")] Account account)
        {
            if (ModelState.IsValid)
            {
                _context.Add(account);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            TypesDropDownList();

            return View(account);
        }

        // GET: Accounts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
                return NotFound();

            var dto = new AccountEditDTO
            {
                Id = account.Id,
                Balance = account.Balance,
                AccountNumber = account.AccountNumber,
                Branch = account.Branch,
                Type = account.Type
            };

            TypesDropDownList();

            return View(dto);
        }

        // POST: Accounts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AccountEditDTO accountDto)
        {
            if (id != accountDto.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                // Load dropdowns
                await UsersDropDownList();
                TypesDropDownList();
                return View(accountDto);
            }

            var account = await _context.Accounts.FindAsync(id);
            if (account == null) 
                return NotFound();

            // Update allowed fields
            account.Balance = accountDto.Balance;
            account.AccountNumber = accountDto.AccountNumber;
            account.Branch = accountDto.Branch;
            account.Type = accountDto.Type;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Accounts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        // POST: Accounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account != null)
            {
                _context.Accounts.Remove(account);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AccountExists(int id)
        {
            return _context.Accounts.Any(e => e.Id == id);
        }


    }
}
