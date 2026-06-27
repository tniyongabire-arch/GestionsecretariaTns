using Microsoft.EntityFrameworkCore;
using GestionsecretariaTns.Models;

namespace GestionsecretariaTns.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Client> Clients { get; set; }
    }
}