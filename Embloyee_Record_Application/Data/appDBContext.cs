
using Microsoft.EntityFrameworkCore;
using Embloyee_Record_Application.Models;

namespace Embloyee_Record_Application.Data
{
    public class appDBContext : DbContext
    {
        public appDBContext(DbContextOptions<appDBContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Role> Roles { get; set; }
    }
}
