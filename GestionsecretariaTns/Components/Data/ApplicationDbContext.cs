using GestionsecretariaTns.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionsecretariaTns.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Depense> Depenses { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Client> Clients { get; set; }

        public DbSet<Service> Services { get; set; }

        public DbSet<Dette> Dettes { get; set; }

        public DbSet<HistoriqueDette> HistoriqueDettes { get; set; }

        public DbSet<PaiementDette> PaiementDettes { get; set; }

        public DbSet<HistoriquePaiementDette> HistoriquePaiementDettes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Dette -> PaiementDette
            modelBuilder.Entity<PaiementDette>()
                .HasOne(p => p.Dette)
                .WithMany()
                .HasForeignKey(p => p.DetteId)
                .OnDelete(DeleteBehavior.NoAction);

            // HistoriquePaiement -> Paiement
            modelBuilder.Entity<HistoriquePaiementDette>()
                .HasOne(h => h.PaiementDette)
                .WithMany()
                .HasForeignKey(h => h.PaiementDetteId)
                .OnDelete(DeleteBehavior.NoAction);

            // HistoriquePaiement -> Dette
            modelBuilder.Entity<HistoriquePaiementDette>()
                .HasOne(h => h.Dette)
                .WithMany()
                .HasForeignKey(h => h.DetteId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}