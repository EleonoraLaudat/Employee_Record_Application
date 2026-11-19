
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
        private readonly IPasswordHasher<Employee> _passwordHasher;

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

        [HttpGet]
        public IActionResult empLogin()
        {
            return View();
        }

        [HttpGet]
        public IActionResult adminLogin()
        {
            return View();
        }

        // EMPLOYEE LOGIN
        [HttpPost]
        public async Task<IActionResult> empLogin(
            EmployeeLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var employee = await _context.Employees
                .Include(e => e.Role)
                .FirstOrDefaultAsync(e => e.Id == model.EmployeeId);

            // Check whether the employee ID exists.
            if (employee == null)
            {
                ModelState.AddModelError("",
                    "Invalid employee ID or password.");

                return View(model);
            }

            // Only employees can use the employee login.
            if (employee.Role == null ||
                employee.Role.RoleName != "Employee")
            {
                ModelState.AddModelError("",
                    "Invalid employee ID or password.");

                return View(model);
            }

            // Verify the password.
            var result = _passwordHasher.VerifyHashedPassword(
                employee,
                employee.PasswordHash,
                model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("",
                    "Invalid employee ID or password.");

                return View(model);
            }

            // Create authentication claims.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    employee.Id.ToString()),

                new Claim(ClaimTypes.Name,
                    employee.FirstName + " " + employee.LastName),

                new Claim(ClaimTypes.Role,
                    employee.Role.RoleName)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // Create authentication cookie.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Employee");
        }

        // ADMIN LOGIN
        [HttpPost]
        public async Task<IActionResult> adminLogin(
            EmployeeLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var admin = await _context.Employees
                .Include(e => e.Role)
                .FirstOrDefaultAsync(e => e.Id == model.EmployeeId);

            // Check whether the administrator ID exists.
            if (admin == null)
            {
                ModelState.AddModelError("",
                    "Invalid administrator ID or password.");

                return View(model);
            }

            // Only administrators can use the admin login.
            if (admin.Role == null ||
                admin.Role.RoleName != "Admin")
            {
                ModelState.AddModelError("",
                    "Invalid administrator ID or password.");

                return View(model);
            }

            // Verify the password.
            var result = _passwordHasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("",
                    "Invalid administrator ID or password.");

                return View(model);
            }

            // Create authentication claims.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    admin.Id.ToString()),

                new Claim(ClaimTypes.Name,
                    admin.FirstName + " " + admin.LastName),

                new Claim(ClaimTypes.Role,
                    admin.Role.RoleName)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // Create authentication cookie.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Admin");
        }
    }
}
