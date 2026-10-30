using System;
using System.Security.Claims;
using CricketScoringApp.Common;
using CricketScoringApp.Data;
using CricketScoringApp.Data.Entities;
using CricketScoringApp.Dto;
using CricketScoringApp.Models.Account;
using CricketScoringApp.Services;
using Dto;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CricketScoringApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _dbContext;
        private readonly IPasswordHasher<Account> _passwordHasher;
        private readonly IAccountService _accountService;
        private readonly IHttpContextAccessor _httpContextAccessor;



        public AccountController(
            AppDbContext dbContext,
            IPasswordHasher<Account> passwordHasher,
            IAccountService accountService,
            IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
            _accountService = accountService;
            _httpContextAccessor = httpContextAccessor;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var accountDto = new AccountDTO
            {
                Email = model.Email,
                Password = model.Password,
                FirstName = model.FirstName,
                LastName = model.LastName,
                // Role = AppRoles.Scorer
            };

            var success = _accountService.Register(accountDto);

            if (!success)
            {
                ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
                return View(model);
            }
            // The very first account on a fresh database becomes the Admin; everyone after that is a Scorer
            // await PromoteFirstAccountAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var dbUser = _accountService.GetUserAccount(
                new AccountDTO { Email = model.Email, Password = model.Password });
            // var dbUser = _dbContext.Accounts.FirstOrDefault(u => u.Email == model.Email);
            if (dbUser is null)
            // || _passwordHasher.VerifyHashedPassword(dbUser, dbUser.PasswordHash, model.Password) ==
            //     PasswordVerificationResult.Failed
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            var webUserContext = new WebUserContext
            {
                Account = dbUser,
            };

            // HttpContext.Session.Set("WebUserContext", webUserContext);
            _httpContextAccessor.HttpContext.Session.Set<WebUserContext>("WebUserContext", webUserContext);

            await SignInAsync(dbUser, model.RememberMe);
            TempData["SuccessMessage"] = "Login successful.";
            return RedirectToLocal(returnUrl);
        }

        private async Task SignInAsync(AccountDTO account, bool isPersistent)
        {
            var role = await _dbContext.Accounts
                                .Where(a => a.Id == account.Id)
                                .Select(a => a.Role)
                                .FirstOrDefaultAsync() ?? AppRoles.Scorer;

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new Claim(ClaimTypes.Name, $"{account.FirstName} {account.LastName}".Trim()),
            new Claim(ClaimTypes.GivenName, account.FirstName),
            new Claim(ClaimTypes.Surname, account.LastName),
            new Claim(ClaimTypes.Email, $"{account.Email}".Trim()),
            new Claim(ClaimTypes.Role, role),
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var properties = new AuthenticationProperties { IsPersistent = isPersistent };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties);
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            return Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl!)
                : RedirectToAction("Index", "Home");
        }

        // private async Task PromoteFirstAccountAsync()
        // {
        //     // If only one account exists, it is the one that was just created
        //     if (await _dbContext.Accounts.CountAsync() != 1) return;

        //     var account = await _dbContext.Accounts.FirstAsync();
        //     account.Role = AppRoles.Admin;
        //     await _dbContext.SaveChangesAsync();
        // }

    }
}