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

        [HttpPost]
        public async Task<IActionResult> empLogin(
            EmployeeLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var employees = await _context.Employees
                .Include(e => e.Role)
                .Where(e =>
                    e.FirstName == model.FirstName &&
                    e.LastName == model.LastName)
                .ToListAsync();

            // Names must identify exactly one account.
            if (employees.Count != 1)
            {
                ModelState.AddModelError("",
                    "Invalid employee name or password.");

                return View(model);
            }

            var employee = employees[0];

            // Only accounts with the Employee role can use this login.
            if (employee.Role == null ||
                employee.Role.RoleName != "Employee")
            {
                ModelState.AddModelError("",
                    "Invalid employee name or password.");

                return View(model);
            }

            var result = _passwordHasher.VerifyHashedPassword(
                employee,
                employee.PasswordHash,
                model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("",
                    "Invalid employee name or password.");

                return View(model);
            }

            var claims = new List<Claim>
{
    new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
    new Claim(ClaimTypes.Name,
        employee.FirstName + " " + employee.LastName),
    new Claim(ClaimTypes.Role, employee.Role.RoleName)
};

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Employee");
        }
    }
}