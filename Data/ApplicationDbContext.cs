using EmployeeAdminPort.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdminPort.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }
        public DbSet<Employee> Employees { get; set; }
    }
}
