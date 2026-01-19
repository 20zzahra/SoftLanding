using Microsoft.EntityFrameworkCore;
using soft_landing.Models;

namespace soft_landing.DAL.Contexts
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        { 

        }
        public DbSet<Worker> Workers { get; set; }


    }
}
