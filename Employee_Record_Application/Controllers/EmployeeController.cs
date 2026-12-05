using Employee_Record_Application.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Employee_Record_Application.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository
            _employeeRepository;

        public EmployeeController(
            IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Profile");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var idClaim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(idClaim, out int employeeId))
                return Unauthorized();

            var employee = await _employeeRepository
                .GetEmployeeByIdAsync(employeeId);

            if (employee == null)
                return NotFound();

            return View(employee);
        }
    }
}