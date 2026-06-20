using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using CricketTournamentTracker.Data;
using CricketTournamentTracker.Models;
using System;
using System.Linq;

namespace CricketTournamentTracker.Controllers
{
    public class AdminController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Security check: Only Admin role can access
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            
            // If BaseController already set a result (e.g. redirected to login), stop
            if (context.Result != null) return;

            var role = context.HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                context.Result = new RedirectToActionResult("Index", "Dashboard", null);
            }
        }

        // List Employees
        public IActionResult Employees()
        {
            var users = _context.AppUsers.OrderByDescending(u => u.UserID).ToList();
            return View(users);
        }

        // Create Employee
        [HttpPost]
        public IActionResult CreateEmployee(string fullName, string email, string password, string role)
        {
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["ErrorMessage"] = "All fields are required.";
                return RedirectToAction("Employees");
            }

            // Check if email already exists
            var existing = _context.AppUsers.FirstOrDefault(u => u.Email == email);
            if (existing != null)
            {
                TempData["ErrorMessage"] = "Email address already registered.";
                return RedirectToAction("Employees");
            }

            var newUser = new AppUser
            {
                FullName = fullName,
                Email = email,
                PasswordHash = HashPassword(password),
                Role = role == "Admin" ? "Admin" : "Employee",
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.AppUsers.Add(newUser);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Employee created successfully.";
            return RedirectToAction("Employees");
        }

        // Edit Employee
        [HttpPost]
        public IActionResult EditEmployee(int userId, string fullName, string email, string password, string role)
        {
            var user = _context.AppUsers.Find(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Employees");
            }

            // Prevent changing role/email of the primary admin to avoid locking out
            if (user.Email == "admin@gmail.com")
            {
                user.FullName = fullName;
                if (!string.IsNullOrEmpty(password))
                {
                    user.PasswordHash = HashPassword(password);
                }
            }
            else
            {
                // Verify email uniqueness if email changed
                if (user.Email != email)
                {
                    var existing = _context.AppUsers.FirstOrDefault(u => u.Email == email);
                    if (existing != null)
                    {
                        TempData["ErrorMessage"] = "Email address already in use.";
                        return RedirectToAction("Employees");
                    }
                }

                user.FullName = fullName;
                user.Email = email;
                user.Role = role == "Admin" ? "Admin" : "Employee";
                if (!string.IsNullOrEmpty(password))
                {
                    user.PasswordHash = HashPassword(password);
                }
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Employee updated successfully.";
            return RedirectToAction("Employees");
        }

        // Delete Employee
        [HttpPost]
        public IActionResult DeleteEmployee(int userId)
        {
            var user = _context.AppUsers.Find(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Employees");
            }

            // Prevent deleting the primary admin
            if (user.Email == "admin@gmail.com")
            {
                TempData["ErrorMessage"] = "Primary administrator cannot be deleted.";
                return RedirectToAction("Employees");
            }

            _context.AppUsers.Remove(user);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Employee deleted successfully.";
            return RedirectToAction("Employees");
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