// ============================================
// AccountController.cs
// Purpose: Handles login and logout for both
// Company and Candidate roles, plus Candidate
// self-registration.
// ============================================

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BidProposalSystem.Data;
using BidProposalSystem.Models;

namespace BidProposalSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _hasher;

        public AccountController(AppDbContext context, IPasswordHasher<User> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        // ------------------------------------------------
        // GET: /Account/CompanyLogin
        // Login form for the Company role only. No register
        // option here — only the pre-seeded "adil" account exists.
        // ------------------------------------------------
        [HttpGet]
        public IActionResult CompanyLogin() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompanyLogin(string username, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Role == "Company");

            // VerifyHashedPassword compares the entered password against
            // the stored hash without ever needing to store/compare plain text.
            if (user == null ||
                _hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View();
            }

            await SignInUser(user);
            return RedirectToAction("Dashboard", "Company");
        }

        // ------------------------------------------------
        // GET: /Account/CandidateLogin
        // Login form for Candidates. Includes a link to Register.
        // ------------------------------------------------
        [HttpGet]
        public IActionResult CandidateLogin() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CandidateLogin(string username, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Role == "Candidate");

            if (user == null ||
                _hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View();
            }

            await SignInUser(user);
            return RedirectToAction("JobList", "Jobs");
        }

        // ------------------------------------------------
        // GET: /Account/Register
        // Candidate self-registration. Role is hardcoded to
        // "Candidate" here — there is no way for a self-registering
        // user to become a Company account through this form.
        // ------------------------------------------------
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string username, string password, string displayName)
        {
            bool usernameTaken = await _context.Users.AnyAsync(u => u.Username == username);
            if (usernameTaken)
            {
                ModelState.AddModelError("", "That username is already taken.");
                return View();
            }

            var newUser = new User
            {
                Username = username,
                DisplayName = displayName,
                Role = "Candidate"   // Hardcoded — never taken from user input.
            };
            newUser.PasswordHash = _hasher.HashPassword(newUser, password);

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            await SignInUser(newUser);
            return RedirectToAction("JobList", "Jobs");
        }

        // ------------------------------------------------
        // Shared helper: issues the signed authentication cookie
        // containing the user's username and role as "claims".
        // Every [Authorize(Roles = "...")] check later in the app
        // reads the Role claim from this same cookie.
        // ------------------------------------------------
        private async Task SignInUser(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("DisplayName", user.DisplayName)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        // ------------------------------------------------
        // POST: /Account/Logout
        // Clears the authentication cookie, ending the session.
        // ------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // ------------------------------------------------
        // GET: /Account/AccessDenied
        // Shown when a logged-in user tries to access a page
        // their role isn't allowed to see.
        // ------------------------------------------------
        public IActionResult AccessDenied() => View();
    }
}