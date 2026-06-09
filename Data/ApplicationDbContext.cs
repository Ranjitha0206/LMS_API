using LMS_API.Models;
using Microsoft.EntityFrameworkCore;
namespace LMS_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            :base(options)
        {

        }

        public DbSet<Employee> EMployees { get; set; }
    }
}
