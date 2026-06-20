using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CricketTournamentTracker.Data;
using CricketTournamentTracker.Models;
using System.Linq;

namespace CricketTournamentTracker.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LOGIN GET
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN POST
        [HttpPost]
        public IActionResult Login(AppUser model)
        {
            if (string.IsNullOrEmpty(model.PasswordHash))
            {
                ViewBag.Message = "Password is required";
                return View();
            }

            var hashedPassword = HashPassword(model.PasswordHash);
            
            // Find user by email
            var user = _context.AppUsers.FirstOrDefault(x => x.Email == model.Email);

            if (user != null)
            {
                // Check if password matches hashed password OR matches legacy plain-text password
                if (user.PasswordHash == hashedPassword || user.PasswordHash == model.PasswordHash)
                {
                    // Auto-migrate legacy plain text password to secure hash
                    if (user.PasswordHash == model.PasswordHash)
                    {
                        user.PasswordHash = hashedPassword;
                        _context.SaveChanges();
                    }

                    HttpContext.Session.SetString("UserName", user.FullName);
                    HttpContext.Session.SetString("UserRole", user.Role);

                    return RedirectToAction("Index", "Dashboard");
                }
            }

            ViewBag.Message = "Invalid Email or Password";
            return View();
        }

        // REGISTER GET
        public IActionResult Register()
        {
            return RedirectToAction("Login");
        }

        // REGISTER POST
        [HttpPost]
        public IActionResult Register(AppUser user)
        {
            return RedirectToAction("Login");
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

        // Helper method to hash password using SHA-256
        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;

            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                var builder = new System.Text.StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}