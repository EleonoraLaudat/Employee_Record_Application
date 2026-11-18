using Employee_Record_Application.Models;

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
