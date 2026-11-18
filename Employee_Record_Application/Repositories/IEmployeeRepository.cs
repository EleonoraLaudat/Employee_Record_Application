
using Employee_Record_Application.Data;
using Employee_Record_Application.Models;
using Employee_Record_Application.Data;
using Employee_Record_Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Employee_Record_Application.Repositories
{
    public interface IEmployeeRepository
    {

        Task<Employee> GetEmployeeByIdAsync(int id);
        Task<List<Employee>> GetAllEmployeesAsync();
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int Id);
    }
}
