using Employee_Record_Application.Models;

namespace Employee_Record_Application.Repositories
{
    public interface IRoleRepository
    {

        Task<Role> GetRoleByIdAsync(int id);
        Task<List<Role>> GetAllRolesAsync();
        Task AddAsync(Role role);
        Task UpdateAsync(Role role);
        Task DeleteAsync(int Id);
    }
}
