using Employee_Record_Application.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Employee_Record_Application.Models;

namespace Employee_Record_Application.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IEmployeeRepository
            _employeeRepository;

        public AdminController(
            IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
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