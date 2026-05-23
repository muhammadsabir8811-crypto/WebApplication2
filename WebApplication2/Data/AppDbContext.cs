using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<user> Users { get; set; }
        public DbSet<product> products { get; set; }

    }
}
