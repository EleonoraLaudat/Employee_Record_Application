using Employee_Record_Application.Data;
using Employee_Record_Application.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Employee_Record_Application.Controllers
{
    public class HomeController : Controller
    {
        private readonly appDBContext _context;

        private readonly IPasswordHasher<Employee>
            _passwordHasher;

        public HomeController(
            appDBContext context,
            IPasswordHasher<Employee> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public IActionResult Index()
        {
            return View();
        }

        // EMPLOYEE LOGIN

        [HttpGet]
        public IActionResult empLogin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> empLogin(
            EmployeeLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool authenticated = await AuthenticateAsync(
                model.EmployeeId,
                model.Password,
                "Employee");

            if (!authenticated)
            {
                ModelState.AddModelError("",
                    "Invalid employee ID or password.");

                return View(model);
            }

            return RedirectToAction("Index", "Employee");
        }

        // ADMIN LOGIN

        [HttpGet]
        public IActionResult adminLogin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> adminLogin(
            AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool authenticated = await AuthenticateAsync(
                model.EmployeeId,
                model.Password,
                "Admin");

            if (!authenticated)
            {
                ModelState.AddModelError("",
                    "Invalid administrator ID or password.");

                return View(model);
            }

            return RedirectToAction("Index", "Admin");
        }

        // SHARED AUTHENTICATION LOGIC

        private async Task<bool> AuthenticateAsync(
            int employeeId,
            string password,
            string requiredRole)
        {
            var employee = await _context.Employees
                .Include(e => e.Role)
                .FirstOrDefaultAsync(
                    e => e.Id == employeeId);

            if (employee == null ||
                employee.Role == null ||
                employee.Role.RoleName != requiredRole ||
                string.IsNullOrWhiteSpace(employee.PasswordHash))
            {
                return false;
            }

            var result =
                _passwordHasher.VerifyHashedPassword(
                    employee,
                    employee.PasswordHash,
                    password);

            if (result == PasswordVerificationResult.Failed)
                return false;

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    employee.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    employee.FirstName + " " +
                    employee.LastName),

                new Claim(
                    ClaimTypes.Role,
                    employee.Role.RoleName)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults
                    .AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults
                    .AuthenticationScheme,
                principal);

            return true;
        }

        // LOGOUT

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults
                    .AuthenticationScheme);

            return RedirectToAction("Index");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}