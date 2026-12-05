using Employee_Record_Application.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Employee_Record_Application.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            appDBContext context,
            IPasswordHasher<Employee> passwordHasher)
        {
            // Create roles if they do not exist.

            if (!await context.Roles.AnyAsync(
                r => r.RoleName == "Employee"))
            {
                context.Roles.Add(new Role
                {
                    RoleName = "Employee"
                });
            }

            if (!await context.Roles.AnyAsync(
                r => r.RoleName == "Admin"))
            {
                context.Roles.Add(new Role
                {
                    RoleName = "Admin"
                });
            }

            await context.SaveChangesAsync();

            var employeeRole = await context.Roles
                .FirstAsync(r => r.RoleName == "Employee");

            var adminRole = await context.Roles
                .FirstAsync(r => r.RoleName == "Admin");

            // Create a test employee.

            if (!await context.Employees.AnyAsync(
                e => e.Email == "employee@school.ca"))
            {
                var employee = new Employee
                {
                    FirstName = "Jane",
                    LastName = "Smith",
                    DateOfBirth = new DateTime(1990, 5, 12),
                    Gender = "Female",
                    Email = "employee@school.ca",
                    PhoneNumber = "905-555-0101",
                    Address = "100 Example Street",
                    Position = "Teacher",
                    Salary = 65000,
                    RoleID = employeeRole.RoleID
                };

                employee.PasswordHash =
                    passwordHasher.HashPassword(
                        employee, "Employee123!");

                context.Employees.Add(employee);
            }

            //Test Admin user

            if (!await context.Employees.AnyAsync(
                e => e.Email == "admin@school.ca"))
            {
                var admin = new Employee
                {
                    FirstName = "Mary",
                    LastName = "Brown",
                    DateOfBirth = new DateTime(1985, 3, 10),
                    Gender = "Female",
                    Email = "admin@school.ca",
                    PhoneNumber = "905-555-0102",
                    Address = "200 Example Street",
                    Position = "Administrator",
                    Salary = 85000,
                    RoleID = adminRole.RoleID
                };

                admin.PasswordHash =
                    passwordHasher.HashPassword(
                        admin, "Admin123!");

                context.Employees.Add(admin);
            }

            await context.SaveChangesAsync();
        }
    }
}