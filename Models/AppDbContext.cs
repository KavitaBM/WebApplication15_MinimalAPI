using Microsoft.EntityFrameworkCore;
using WebApplication15.Models;

namespace WebApplication15.Models
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }

    }
}
