
using Employee_Record_Application.Data;
using Employee_Record_Application.Models;
using Employee_Record_Application.Data;
using Employee_Record_Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Employee_Record_Application.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly appDBContext _context;

        public RoleRepository(appDBContext context)
        {
            _context = context;
        }

        public async Task<Role> GetRoleByIdAsync(int id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task AddAsync(Role role)
        {
            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Role role)
        {
            _context.Entry(role).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            Role role = await _context.Roles.FindAsync(id);

            if (role != null)
            {
                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
            }
        }
    }
}
