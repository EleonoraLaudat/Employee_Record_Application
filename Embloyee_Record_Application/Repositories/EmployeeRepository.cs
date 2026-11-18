using Embloyee_Record_Application.Models;
using Employee_Record_Application.Data;
using Microsoft.EntityFrameworkCore;

namespace Employee_Record_Application.Repositories
{
    public class EmployeeRepository implements IEmployeeRepository
    {
          private readonly appDBContext _context;
    public RoleRepository(appDBContext context)
    {
        _context = context;
    }
    public async Task<Employee> GetEmployeeByIdAsync(int id)
    {
        return await _context.Employees.FindAsync(id);
    }
    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await _context.Employees.ToListAsync();
    }
    public async Task AddAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
    }
    public async Task UpdateAsync(Employee employee)
    {
        _context.Entry(employee).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee != null)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }
    }
}
}
