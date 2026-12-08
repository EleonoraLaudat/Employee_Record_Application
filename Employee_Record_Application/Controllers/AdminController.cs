using Employee_Record_Application.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Employee_Record_Application.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Employee_Record_Application.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHasher<Employee> _passwordHasher;

        public AdminController(
            IEmployeeRepository employeeRepository,
            IRoleRepository roleRepository,
            IPasswordHasher<Employee> passwordHasher)
        {
            _employeeRepository = employeeRepository;
            _roleRepository = roleRepository;
            _passwordHasher = passwordHasher;
        }

        public IActionResult Index()
        {
            return RedirectToAction("empRecords");
        }

        [HttpGet]
        public async Task<IActionResult> empRecords()
        {
            var employees = await _employeeRepository
                .GetAllEmployeesAsync();

            return View(employees);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _employeeRepository
                .GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound();

            var model = new EmployeeEditViewModel
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                Gender = employee.Gender,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Address = employee.Address,
                Position = employee.Position,
                Salary = employee.Salary
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new EmployeeCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
        EmployeeCreateViewModel model)

        {
            if (!model.BackgroundCheckClear)
            {
                ModelState.AddModelError(
                    nameof(model.BackgroundCheckClear),
                    "The employee must pass a background check.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var roles = await _roleRepository.GetAllRolesAsync();

            var employeeRole = roles.FirstOrDefault(
                r => r.RoleName == "Employee");

            if (employeeRole == null)
            {
                ModelState.AddModelError("",
                    "Employee role could not be found.");

                return View(model);
            }

            var employee = new Employee
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                Position = model.Position,
                Salary = model.Salary,
                RoleID = employeeRole.RoleID
            };

            // Hash the password before saving
            employee.PasswordHash =
                _passwordHasher.HashPassword(
                    employee, model.Password);

            await _employeeRepository.AddAsync(employee);

            TempData["SuccessMessage"] =
                $"Employee created successfully. Employee ID: {employee.Id}";

            return RedirectToAction("empRecords");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            //prevent administrators from deleting themselves.
            if (currentUserId == id.ToString())
            {
                TempData["ErrorMessage"] =
                    "You cannot delete your own account.";

                return RedirectToAction("empRecords");
            }

            var employee = await _employeeRepository
                .GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound();

            //Protect other administrator accounts.
            var role = await _roleRepository
                .GetRoleByIdAsync(employee.RoleID);

            if (role == null || role.RoleName != "Employee")
            {
                TempData["ErrorMessage"] =
                    "Only employee accounts can be deleted.";

                return RedirectToAction("empRecords");
            }

            await _employeeRepository.DeleteAsync(id);

            TempData["SuccessMessage"] =
                "Employee deleted successfully.";

            return RedirectToAction("empRecords");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
    int id,
    EmployeeEditViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var employee = await _employeeRepository
                .GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound();

            employee.FirstName = model.FirstName;
            employee.LastName = model.LastName;
            employee.DateOfBirth = model.DateOfBirth;
            employee.Gender = model.Gender;
            employee.Email = model.Email;
            employee.PhoneNumber = model.PhoneNumber;
            employee.Address = model.Address;
            employee.Position = model.Position;
            employee.Salary = model.Salary;

            await _employeeRepository.UpdateAsync(employee);

            TempData["SuccessMessage"] =
                "Employee record updated successfully.";

            return RedirectToAction("empRecords");
        }
    }
}